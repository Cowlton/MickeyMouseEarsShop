namespace YourWebsite.Models
{
    public class Images
    {
        public int imageID { get; set; }
        public int product_ID { get; set; }
        public string Image { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsSecondary { get; set; }
    }
}
