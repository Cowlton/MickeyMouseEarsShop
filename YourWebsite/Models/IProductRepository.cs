namespace YourWebsite.Models
{
    public interface IProductRepository
    {
        public IEnumerable<Product> GetAllProducts();
        Product GetProduct(int id);
        void UpdateProduct(Product product);
        public void InsertProduct(Product productToInsert);
        public IEnumerable<Images> GetImages(Product product);
        public void AssignPrimaryImage(Product product);
        public void AssignSecondaryImage(Product product);
        public void DeleteProduct(Product product);
    }
}
