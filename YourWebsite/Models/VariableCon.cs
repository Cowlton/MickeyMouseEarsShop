namespace YourWebsite.Models
{
    public static class VariableCon
    {
        public static List<string> _imageName = new List<string>();
        public static ImageRepository IRepository;
        public static ProductRepository PRepository;
        public static UploadModel UploadModel;
        public static bool HasImage = false;

        public static IEnumerable<Image> GetImages(Product prod)
        {
            return PRepository.GetImages(prod);
        }

        public static Image GetImage(string imageName, Product prod)
        {
          return IRepository.GetImage(imageName, prod);
        }
        public static Image GetImage(int imageId)
        {
          return IRepository.GetImage(imageId);
        }

        public static IEnumerable<Image> GetPrimaryImages(IEnumerable<Product> prods)
        {
            var result = new List<Image>();
            foreach (var prod in prods)
            {
                var id = prod.PrimaryImage_Id;
                GetImage(id);
                result.Add(GetImage(id));
            }
            return result;
        }
        public static IEnumerable<Category> FindCategories()
        {
            var categoryList = PRepository.GetCategories();
            return categoryList;
        }

        public static IEnumerable<Product> GetProductsInCollection(Category category)
        {
            var productList = PRepository.GetProductsInCollection(category.CategoryID);
            return productList;
        }
        
    }
}
