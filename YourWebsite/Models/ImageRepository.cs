using System.Data;
using System.Net.Mime;
using Dapper;
namespace YourWebsite.Models
{
    public class ImageRepository : IImageRepository
    {

        private readonly IDbConnection _conn;
        public ImageRepository(IDbConnection conn)
        {
            _conn = conn;
        }
        public Image GetImage(int id)
        {
            return _conn.QuerySingle<Image>("SELECT * FROM IMAGES WHERE IMAGEID = @id", new { id });
        }

        public Image GetImage(string imageName, Product prod )
        {
            Console.WriteLine($"Product ID = {prod.ProductID}");
            Console.WriteLine($"imageName Name = {imageName}");
            return _conn.QuerySingle<Image>("SELECT * FROM IMAGES WHERE ImageName = @Name and Product_ID = @id", new { name = imageName, id = prod.ProductID });
        }
    
    }
}
