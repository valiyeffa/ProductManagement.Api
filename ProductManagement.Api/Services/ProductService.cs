using ProductManagement.Api.DTOs;
using ProductManagement.Api.Models;
using ProductManagement.Api.Repositories;

namespace ProductManagement.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllAsync(int pageNumber, int pageSize)
    {
        return await _productRepository.GetAllAsync(pageNumber, pageSize);
    }

    public async Task<int> GetProductCountAsync()
    {
        return await _productRepository.GetProductCountAsync();
    }

    public async Task<Product> GetExpensiveProductsAsync()
    {
        return await _productRepository.GetExpensiveProductsAsync();
    }

    public async Task<IEnumerable<Product>> GetFilteredAsync(ProductFilterDto filter)
    {
        return await _productRepository.GetFilteredAsync(filter);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price
        };

        await _productRepository.AddAsync(product);

        return product;
    }

    public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
        {
            return null;
        }

        product.Name = dto.Name;
        product.Price = dto.Price;

        await _productRepository.UpdateAsync(product);

        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _productRepository.DeleteAsync(id);
    }
}