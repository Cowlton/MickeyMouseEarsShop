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
        
    }
}
