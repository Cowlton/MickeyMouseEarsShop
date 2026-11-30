using System.Collections;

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
        public int PrimaryImage_Id { get; set; }
        public int SecondaryImage_Id { get; set; }
        public bool InStock { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public IEnumerable<Image> Images { get; set; }
    }
}