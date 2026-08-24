using Microsoft.AspNetCore.Mvc;
using YourWebsite.Models;
using System.Diagnostics;

namespace YourWebsite.Controllers
{
    public class ProductController : Controller
    {
        [HttpPost]
        public async Task<IActionResult> Upload(List<IFormFile> imageFiles, Product product)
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
                var fileName = imageFiles[i].FileName;
                isPrimaryMeta[i] = Request.Form[$"meta[{fileName}][primary]"] == "true";
                isSecondaryMeta[i] = Request.Form[$"meta[{fileName}][secondary]"] == "true";

                if (isPrimaryMeta[i] && isSecondaryMeta[i])
                    isSecondaryMeta[i] = false;

                if (isPrimaryMeta[i]) anyPrimaryChecked = true;
                if (isSecondaryMeta[i]) anySecondaryChecked = true;
            }

            Image primaryImage = null;
            Image secondaryImage = null;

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

                if (!anyPrimaryChecked && i == 0)
                    isPrimary = true;

                if (!anySecondaryChecked && i == 1)
                    isSecondary = true;

                var newImage = new Image()
                {
                    ImageName = imageFile.FileName,
                    IsPrimary = isPrimary,
                    IsSecondary = isSecondary,
                    product_ID = productId
                };

                var image = InsertImage(newImage);

                if (isPrimary)
                    primaryImage = image;

                if (isSecondary)
                    secondaryImage = image;
            }

            if (primaryImage != null)
                AssignPrimaryImage(product, primaryImage);

            if (secondaryImage != null)
                _repo.AssignSecondaryImage(product, secondaryImage);

            return RedirectToAction("Index");
        }
        

        private readonly IProductRepository _repo;
        
        public ProductController(IProductRepository repo)
        {
            this._repo = repo;
        }
        public IActionResult Index(string query)
        {
            IEnumerable<Product> product;

            if (!string.IsNullOrWhiteSpace(query))
            {
                var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var condensedQuery = string.Concat(words).ToLowerInvariant();

                product = _repo.SearchProducts(query).OrderByDescending(p =>
                {
                    var name = p.Name?.ToLowerInvariant() ?? "";
                    var wordMatches = words.Count(w => name.Contains(w.ToLowerInvariant()));
                    var letterMatches = condensedQuery.Count(c => name.Contains(c));
                    return (wordMatches, letterMatches);
                });
            }
            else
            {
                product = _repo.GetAllProducts();
            }

            return View(product);
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        public IActionResult ViewProduct(int id)
        {
            var product = _repo.GetProduct(id);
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
                var prodId = _repo.InsertProduct(productToInsert);
                var product = _repo.GetProduct(prodId);
                Console.WriteLine("Insert Product To Database called");
                await Upload(imageFiles,product);
            }
            
            return RedirectToAction("Index");
        }

        public void AssignPrimaryImage(Product toAssign, Image imageToAssign)
        {
            Console.WriteLine("Assigning Primary Image called");
            _repo.AssignPrimaryImage(toAssign,imageToAssign);
        }

        public Image InsertImage(Image imageToInsert)
        {
            
           var imgId = _repo.InsertImage(imageToInsert);
           var image = VariableCon.IRepository.GetImage(imgId);
           Console.WriteLine("Insert Image called");
           return image;
           
        }

        public IEnumerable<Image> GetImages(Product prod)
        {
            var images =_repo.GetImages(prod);
            return images;
        }
        
    }
}
