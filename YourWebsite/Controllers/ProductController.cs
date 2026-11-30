using Microsoft.AspNetCore.Mvc;
using YourWebsite.Models;
using System.Diagnostics;


namespace YourWebsite.Controllers
{
    public class ProductController(IProductRepository repo) : Controller
    {
        [HttpPost]
        public async Task<IActionResult> Upload(List<IFormFile> imageFiles, Product product, bool addDefault)
        {
            Console.WriteLine("Upload Image called");
            if (imageFiles.Count == 0)
            {
                Console.WriteLine("Upload Image Canceled");
                return Content("No file selected");
            }

            int productId = product.ProductID;

            bool anyPrimaryChecked = false;
            bool anySecondaryChecked = false;
            bool[] isPrimaryMeta = new bool[imageFiles.Count];
            bool[] isSecondaryMeta = new bool[imageFiles.Count];

            for (int i = 0; i < imageFiles.Count; i++)
            {
                isPrimaryMeta[i] = Request.Form[$"primary"] == "true";
                isSecondaryMeta[i] = Request.Form[$"secondary"] == "true";
                
                Console.WriteLine($"file {i} primaryMeta has the value: {isPrimaryMeta[i]}");
                Console.WriteLine($"file {i} secondaryMeta has the value: {isSecondaryMeta[i]}");

                if (isPrimaryMeta[i] && isSecondaryMeta[i])
                    isSecondaryMeta[i] = false;

                if (isPrimaryMeta[i]) anyPrimaryChecked = true;
                if (isSecondaryMeta[i]) anySecondaryChecked = true;
            }

            for (int i = 0; i < imageFiles.Count; i++)
            {
                var imageFile = imageFiles[i];
                if (imageFile.Length == 0) continue;

                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images", imageFile.FileName);

                await using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                bool isPrimary = isPrimaryMeta[i];
                bool isSecondary = isSecondaryMeta[i];
                
                string primaryText = isPrimary == true ? "is" : "is not";
                Console.WriteLine($"file {i+1} {primaryText} primary");
                
                string secondaryText = isSecondary == true ? "is" : "is not";
                Console.WriteLine($"file {i+1} {secondaryText} secondary");

                if (addDefault)
                {
                    if (!anyPrimaryChecked && i == 0)
                        isPrimary = true;

                    if (!anySecondaryChecked && i == 1)
                        isSecondary = true;
                }
                
                var newImage = new Image()
                {
                    ImageName = imageFile.FileName,
                    IsPrimary = isPrimary,
                    IsSecondary = isSecondary,
                    product_ID = productId
                };

                var image = InsertImage(newImage);
                var imageId = VariableCon.GetImage(image.ImageName, product).imageID;
                if (isPrimary)
                {
                    Console.WriteLine($"imageID: {imageId} is primary");
                    repo.AssignPrimaryImage(product, imageId);
                }
                
                if (isSecondary)
                {
                    Console.WriteLine($"imageID: {imageId} is secondary");
                    repo.AssignSecondaryImage(product, imageId);
                }
                    
            }
            
            return RedirectToAction("Index");
        }


        public IActionResult Index(string query)
        {
            IEnumerable<Product> product;

            if (!string.IsNullOrWhiteSpace(query))
            {
                var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var condensedQuery = string.Concat(words).ToLowerInvariant();

                product = repo.SearchProducts(query).OrderByDescending(p =>
                {
                    var name = p.Name?.ToLowerInvariant() ?? "";
                    var wordMatches = words.Count(w => name.Contains(w.ToLowerInvariant()));
                    var letterMatches = condensedQuery.Count(c => name.Contains(c));
                    return (wordMatches, letterMatches);
                });
            }
            else
            {
                product = repo.GetAllProducts();
            }

            return View(product);
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        public IActionResult ViewProduct(int id)
        {
            var product = repo.GetProduct(id);
            return View(product);
        }
        
        [HttpPost]
        public async Task<IActionResult> InsertProductToDatabase(List<IFormFile> imageFiles, Product productToInsert)
        {
            Console.WriteLine($"Files received: {imageFiles?.Count ?? 0}");
            
            if (imageFiles == null || imageFiles.Count == 0)
            {
                Console.WriteLine("Upload Image Failed");
            }
            else
            {
                var prodId = repo.InsertProduct(productToInsert);
                var product = repo.GetProduct(prodId);
                Console.WriteLine("Insert Product To Database called");
                await Upload(imageFiles,product,true);
            }
            
            return RedirectToAction("Index");
        }
        
        public Image InsertImage(Image imageToInsert)
        {
            
           var imgId = repo.InsertImage(imageToInsert);
           var image = VariableCon.IRepository.GetImage(imgId);
           Console.WriteLine("Insert Image called");
           return image;
           
        }

        public IEnumerable<Image> GetImages(Product prod)
        {
            var images =repo.GetImages(prod);
            return images;
        }

        public IActionResult RemoveProduct(int id)
        {
            Console.WriteLine($"ID = {id}");
            var product = GetProduct(id);
            var imageNameList = new List<string>();
            
            Console.WriteLine($"Product ID = {product.ProductID}");
            Console.WriteLine($"Product Name = {product.Name}");
            foreach (var image in GetImages(product))
            {
                var fileName = image.ImageName;
                imageNameList.Add(fileName);
            }
            Console.WriteLine("Delete Product called");
            repo.DeleteProduct(product);
            
            DeleteImages(imageNameList);
            
            return RedirectToAction("Index");
        }

        public void DeleteImages(List<string> imageNames)
        {
            foreach (var imageName in imageNames)
            {
                Console.WriteLine(imageName);
                if (repo.CanDeleteImage(imageName))
                {
                    Console.WriteLine($"{imageName} Can Be Deleted");
                    string filePath = $@"wwwroot\Images\{imageName}";

                    if (System.IO.File.Exists(filePath))
                    {
                        Console.WriteLine($"Deleting Image at {filePath}");
                        System.IO.File.Delete(filePath);
                    }
                    else
                    {
                        Console.WriteLine($"Image At {filePath} Not Found");
                    }
                }
            }
            
        }
        
        public Product GetProduct(int id)
        {
            return repo.GetProduct(id);
        }

        public IActionResult UpdateProduct(int id)
        {
            Product product = repo.GetProduct(id);
            return View(product);
        }

        public IActionResult Collections()
        {
            return View();
        }
        
        public async Task<IActionResult> UpdateProductToDatabase(List<IFormFile> imageFiles, Product product, int? primary, int? secondary, string? imagesToDelete, int? categoryId)
        {
            if (imagesToDelete != null)
            {
                List<int> imageIDs = imagesToDelete
                    .Split(',')
                    .Select(int.Parse)
                    .ToList();
                List<string> imageNames = new List<string>();
                foreach (int imageId in imageIDs)
                {
                    var image = VariableCon.GetImage(imageId);
                    imageNames.Add(image.ImageName);
                    repo.DeleteImage(image.imageID);
                }
                DeleteImages(imageNames);
            }
            Console.WriteLine(categoryId);
            repo.AssignCategory(product, categoryId);
            
            if (primary.HasValue)
            {
                Console.WriteLine($"Image with ID {primary.Value} needs to be updated to primary");
                
                repo.ClearPrimaryImage(product);
                repo.AssignPrimaryImage(product, primary.Value);
                Console.WriteLine($"Updated image with id: {primary.Value}");
            }
            if (secondary.HasValue)
            {
                Console.WriteLine($"Image with ID {secondary.Value} needs to be updated secondary");
                
                repo.ClearSecondaryImage(product);
                repo.AssignSecondaryImage(product, secondary.Value);
                
                Console.WriteLine($"Updated image with id: {secondary.Value}");
            }
            if (imageFiles.Count == 0)
            {
                Console.WriteLine("Upload Image Failed");
            }
            else
            {
                await Upload(imageFiles,product,false);
            }
            
            repo.UpdateProduct(product);
            
            return RedirectToAction("ViewProduct", new { id = product.ProductID });
        }
        

        
        
    }
}
