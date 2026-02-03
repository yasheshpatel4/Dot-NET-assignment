using DAL.Models;
using DAL.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync() => await _productRepository.GetAllAsync();
        public async Task<Product> GetProductByIdAsync(int id) => await _productRepository.GetByIdAsync(id);
        public async Task<int> GetProductCountAsync() => await _productRepository.GetTotalCountAdoAsync();

        // Add, Edit with Business Logic Validation (Feature BLL Task)
        public async Task AddProductAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Contains("Price"))
            {
                throw new ArgumentException("Product name cannot be empty or contain the word 'Price'.");
            }
            if (product.Price <= 0)
            {
                throw new ArgumentException("Price must be positive.");
            }
            await _productRepository.AddAsync(product);
        }
    }
}
