namespace YourWebsite.Models
{
    public class Product
    {
        public Product()
        {
        }

        public int ProductID { get; set; }
        public string Name { get; set; }
        public bool Available { get; set; }
        public int PrimaryImageId { get; set; }
        public int SecondaryImageId { get; set; }
        public bool InStock { get; set; }
        public double Price { get; set; }
        public IEnumerable<Images> Images { get; set; }
    }
}