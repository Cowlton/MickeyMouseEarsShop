namespace YourWebsite.Models
{
    public static class VariableCon
    {
        public static List<string> imageName = new List<string>();
        public static ImageRepository IRepository;
        public static ProductRepository PRepository;
        public static UploadModel UploadModel;
        public static bool HasImage = false;

        public static IEnumerable<Image> GetImages(Product prod)
        {
            return PRepository.GetImages(prod);
        }
    }
}
