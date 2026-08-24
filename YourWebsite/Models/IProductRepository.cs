namespace YourWebsite.Models
{
    public interface IProductRepository
    {
        public IEnumerable<Product> GetAllProducts();
        Product GetProduct(int id);
        void UpdateProduct(Product product);
        public int InsertProduct(Product productToInsert);
        public IEnumerable<Product> SearchProducts(string query);
        public IEnumerable<Image> GetImages(Product product);
        public void AssignPrimaryImage(Product product,Image image);
        public void AssignSecondaryImage(Product product,Image image);
        public int InsertImage(Image imageToInsert);
        public void SetImageProductId(Image imageToUpdate, int productid);
        public void SetProductImages(Product product, int PImageID, int SImageID);
        public void DeleteProduct(Product product);
    }
}
