using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Presentation.Contracts.User;
using Constants = WarehouseWeb.Presentation.Other.Constants;

namespace WarehouseWeb.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        await _authService.Register(request.Username, request.Password, request.Email);
        return Ok();
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
    {
        var token = await _authService.Login(request.Username, request.Password);
        
        Response.Cookies.Append(Constants.JwtCookieName, token, Constants.CookieOptions);
        
        return Ok(token);
    }
}