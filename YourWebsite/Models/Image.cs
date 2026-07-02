namespace YourWebsite.Models
{
    public class Image
    {
        public int imageID { get; set; }
        public int product_ID { get; set; }
        public required string ImageName { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsSecondary { get; set; }
    }
}
