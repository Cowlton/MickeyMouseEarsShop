using System.Data;
using System.Collections.Generic;
using Dapper;

namespace YourWebsite.Models
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnection _conn;

        public ProductRepository(IDbConnection conn)
        {
            _conn = conn;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _conn.Query<Product>("SELECT * FROM PRODUCTS;");
        }

        public Product GetProduct(int id)
        {
            return _conn.QuerySingle<Product>("SELECT * FROM PRODUCTS WHERE PRODUCTID = @id", new { id = id });
        }

        public void UpdateProduct(Product product)
        {
            _conn.Execute("UPDATE products SET Name = @name, Price = @price WHERE ProductID = @id",
                new { name = product.Name, price = product.Price, id = product.ProductID });
        }

        public void InsertProduct(Product productToInsert)
        {
            _conn.Execute("INSERT INTO products (NAME, PRICE, PRIMARYIMAGE_ID,SECONDARYIMAGE_ID) VALUES (@name, @price, @primaryImageId, @secondaryImageId);",
                new { name = productToInsert.Name, price = productToInsert.Price, primaryImageId = productToInsert.PrimaryImageId, secondaryImageId = productToInsert.SecondaryImageId });
        }


        public IEnumerable<Images> GetImages(Product product)
        {
            return _conn.Query<Images>("SELECT I.Image FROM IMAGES AS I JOIN PRODUCTS AS P ON I.product_ID = P.ProductID;");
        }

        public void AssignPrimaryImage(Product product)
        {
            var imageList = GetImages(product);
            foreach (var image in imageList)
            {
                if (image.IsPrimary)
                {
                    product.PrimaryImageId = image.imageID;
                    return;
                }
            }
        }

        public void AssignSecondaryImage(Product product)
        {
            var imageList = GetImages(product);
            foreach (var image in imageList)
            {
                if (image.IsSecondary)
                {
                    product.SecondaryImageId = image.imageID;
                    return;
                }
            }
        }
        public void DeleteProduct(Product product)
        {
            _conn.Execute("DELETE FROM Images WHERE Product_ID = @id;", new { id = product.ProductID });
            _conn.Execute("DELETE FROM Products WHERE ProductID = @id;", new { id = product.ProductID });
        }
    }
}
