using System.Collections.Generic;
using System.Threading.Tasks;
using VuongThiMyHoa_2380600688.Models;

namespace VuongThiMyHoa_2380600688.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}
