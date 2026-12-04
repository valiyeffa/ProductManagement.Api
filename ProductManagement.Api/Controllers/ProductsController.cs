using Microsoft.AspNetCore.Mvc;
using ProductManagement.Api.DTOs;
using ProductManagement.Api.Models;
using ProductManagement.Api.Services;

namespace ProductManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int pageNumber, int pageSize)
    {
        var products = await _productService.GetAllAsync(pageNumber, pageSize);

        return Ok(products);
    }

    [HttpGet("expensiveProduct")]
    public async Task<IActionResult> GetExpensiveProduct()
    {
        var products = await _productService.GetExpensiveProductsAsync();

        return Ok(products);
    }

    [HttpGet("productCount")]
    public async Task<IActionResult> GetProductCount()
    {
        var products = await _productService.GetProductCountAsync();

        return Ok(products);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetFilteredAll([FromQuery] ProductFilterDto filter)
    {
        var products = await _productService.GetFilteredAsync(filter);

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = await _productService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        var product = await _productService.UpdateAsync(id, dto);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await _productService.DeleteAsync(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}