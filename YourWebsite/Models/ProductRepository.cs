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
            return _conn.QuerySingle<Product>("SELECT * FROM PRODUCTS WHERE PRODUCTID = @id", new { id });
        }

        public void UpdateProduct(Product product)
        {
            _conn.Execute("UPDATE products SET Name = @name, Price = @price WHERE ProductID = @id;",
                new { name = product.Name, price = product.Price, id = product.ProductID});
        }

        public int InsertProduct(Product productToInsert)
        {
            var sql = @"
INSERT INTO products (NAME, PRICE)
VALUES (@name, @price);

SELECT LAST_INSERT_ID();
";
            int newId = _conn.ExecuteScalar<int>(sql, new { name = productToInsert.Name,
                price = productToInsert.Price
            });

            return newId;
        }
        
        public int InsertImage(Image imageToInsert)
        {
            
            var sql = @"
INSERT INTO Images (product_ID, IMAGENAME, ISPRIMARY,ISSECONDARY)
VALUES (@productID, @name, @Primary, @Secondary);

SELECT LAST_INSERT_ID();
";
            int newId = _conn.ExecuteScalar<int>(sql, new {productID = imageToInsert.product_ID, name = imageToInsert.ImageName, Primary = imageToInsert.IsPrimary, Secondary = imageToInsert.IsSecondary});

            return newId;
            
        }
        public void SetImageProductId(Image imageToUpdate,  int productid)
        {
            _conn.Execute("UPDATE Images SET Product_ID = @ProductID WHERE ImageID = @id;",
                new { ProductID = productid , id = imageToUpdate.imageID});
        }

        public void SetProductImages(Product product,int PImageID, int SImageID)
        {
            _conn.Execute("UPDATE Images SET PrimaryImage_ID = @PrimaryImageID, SecondaryImage_ID = @SecondaryImageID WHERE ImageID = @id",
                new { PrimaryImageID = PImageID, SecondaryImageID = SImageID, id = product.ProductID });
        }

        public IEnumerable<Product> SearchProducts(string query)
        {
            var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var conditions = words.Select((w, i) => $"Name LIKE @w{i}");
            var sql = $"SELECT * FROM PRODUCTS WHERE {string.Join(" OR ", conditions)}";
            var parameters = new DynamicParameters();
            for (int i = 0; i < words.Length; i++)
                parameters.Add($"w{i}", $"%{words[i]}%");
            return _conn.Query<Product>(sql, parameters);
        }

        public IEnumerable<Image> GetImages(Product product)
        {
            return _conn.Query<Image>("SELECT * From Images WHERE Product_ID = @id;",
                new { id = product.ProductID });
        }

        public void AssignPrimaryImage(Product product,Image image)
        {
            _conn.Execute("UPDATE Images SET IsPrimary = 1 WHERE IMAGEID = @id", new { id = image.imageID });
            _conn.Execute("UPDATE Products SET PrimaryImage_ID = @PrimaryImageID WHERE ProductID = @id",
                new { PrimaryImageID = image.imageID, id = product.ProductID });
        }
        public void AssignPrimaryImage(Product product,int image)
        {
            _conn.Execute("UPDATE Images SET IsPrimary = 1 WHERE IMAGEID = @id", new { id = image });
            _conn.Execute("UPDATE Products SET PrimaryImage_ID = @PrimaryImageID WHERE ProductID = @id",
                new { PrimaryImageID = image, id = product.ProductID });
        }

        public void ClearPrimaryImage(Product product)
        {
            _conn.Execute("UPDATE Images SET IsPrimary = 0 WHERE Product_ID = @id AND IsPrimary = 1;", new { id = product.ProductID });
            Console.WriteLine("Cleared image with id " + product.PrimaryImage_Id);
        }
        public void ClearSecondaryImage(Product product)
        {
            _conn.Execute("UPDATE Images SET IsSecondary = 0 WHERE Product_ID = @id AND IsSecondary = 1;", new { id = product.ProductID });
        }

        public void AssignSecondaryImage(Product product, Image image)
        {
            _conn.Execute("UPDATE Images SET IsSecondary = 1 WHERE IMAGEID = @id", new { id = image.imageID });
            
            _conn.Execute("UPDATE Products SET SecondaryImage_ID = @SecondaryImage_ID WHERE ProductID = @id",
                new { SecondaryImage_ID = image.imageID, id = product.ProductID });
        } 
        public void AssignSecondaryImage(Product product,int image)
        {
            _conn.Execute("UPDATE Images SET IsSecondary = 1 WHERE IMAGEID = @id", new { id = image });
            _conn.Execute("UPDATE Products SET SecondaryImage_ID = @SecondaryImage_ID WHERE ProductID = @id",
                new { SecondaryImage_ID = image, id = product.ProductID });
        }
        public void DeleteProduct(Product product)
        {
            _conn.Execute("DELETE FROM Images WHERE Product_ID = @id;", new { id = product.ProductID });
            _conn.Execute("DELETE FROM Products WHERE ProductID = @id;", new { id = product.ProductID });
        }
        public bool CanDeleteImage(string imageName)
        {
            var usage = _conn.Query<Image>(
                "SELECT * FROM Images WHERE IMAGENAME = @imageName;",
                new { imageName }
            );
            return !usage.Any();
        }

        public void DeleteImage(int imageName)
        {
            _conn.Execute("DELETE FROM Images WHERE IMAGEID = @id;", new { id = imageName });
        }

        public void AssignCategory(Product product, int? categoryId)
        {
            if (categoryId != null)
            {
                _conn.Execute("UPDATE Products SET CategoryID = @categoryId WHERE ProductID = @id;",new {categoryId, id = product.ProductID});
            }
            else
            {
                _conn.Execute("UPDATE Products SET CategoryID = null WHERE ProductID = @id;",new {id = product.ProductID});
            }
        }

        public IEnumerable<Category> GetCategories()
        {
            return _conn.Query<Category>("SELECT * FROM categories;");
        }

        public IEnumerable<Product> GetProductsInCollection(int categoryId)
        {
            return _conn.Query<Product>("SELECT * FROM Products WHERE CategoryID = @categoryId;", new { categoryId });
        }

       
    }
}
