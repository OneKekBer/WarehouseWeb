using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WarehouseWeb.Business.Other.Interfaces;
using WarehouseWeb.Data.Entities;

namespace WarehouseWeb.Business.Other;

public class JwtProvider : IJwtProvider
{
    private readonly JwtOptions _options;

    public JwtProvider(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string GenerateToken(UserEntity user)
    {
        Claim[] claims = [ new("userId", user.Id.ToString()) ]; 
        
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            signingCredentials: signingCredentials,
            expires: DateTime.Now.AddHours(_options.ExpiresHours),
            claims: claims);
        
        return new JwtSecurityTokenHandler().WriteToken(token); 
    }
}