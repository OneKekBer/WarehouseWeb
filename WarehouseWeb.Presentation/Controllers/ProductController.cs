using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WarehouseWeb.Presentation.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    [Authorize]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllProducts()
    {
        return Ok("All products)");
    }
}