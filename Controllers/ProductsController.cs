using Microsoft.AspNetCore.Mvc;
using MyVectorStore.Services;
using MyVectorStore.ViewModels;

namespace MyVectorStore.Controllers;

[ApiController]
[Route("v1/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _productService.GetAllAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductViewModel model, CancellationToken ct)
    {
        try
        {
            var product = await _productService.CreateAsync(model, ct);
            return Created($"/v1/products/{product.Id}", product);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
