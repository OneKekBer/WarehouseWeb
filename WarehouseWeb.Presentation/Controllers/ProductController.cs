using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseWeb.Business.Dto;
using WarehouseWeb.Business.Services.Interfaces;

namespace WarehouseWeb.Presentation.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }
    
    [Authorize(Policy = "ManagerAccess")]
    [HttpPost("create")]
    public async Task<IActionResult> RegisterProduct([FromBody] RegisterProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var res = await _productService.RegisterProduct(request, cancellationToken);
        if (res.IsSuccess) return Ok();
        return NotFound(res.Error!.Message);
    }
}