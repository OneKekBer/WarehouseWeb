using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseWeb.Business.Dto;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Business.Validation;

namespace WarehouseWeb.Presentation.Controllers;

[ApiController]
[Route("api/warehouse")]
public class WarehouseController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;
    
    public WarehouseController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [Authorize(Policy = "ManagerAccess")]
    [HttpPost("create")]
    public async Task<IActionResult> CreateWarehouse([FromBody] CreateWarehouseRequest request,
        CancellationToken cancellationToken = default)
    {
        var validator = new WarehouseValidator();
        var res = await validator.ValidateAsync(request, cancellationToken);
        
        if (!res.IsValid)
            return BadRequest(res.Errors);
        
        var result = await _warehouseService.Create(request, cancellationToken);
        
        return Ok(result.Value);
    }
}