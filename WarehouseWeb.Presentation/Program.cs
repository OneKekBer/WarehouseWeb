using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Business.Other;
using WarehouseWeb.Business.Other.Interfaces;
using WarehouseWeb.Business.Services;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Data;
using WarehouseWeb.Data.Repositories;
using WarehouseWeb.Data.Repositories.Interfaces;
using WarehouseWeb.Presentation.Middlewares;
using WarehouseWeb.Presentation.Other.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));
builder.Services.AddDbContext<DatabaseContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("LocalDatabase"));
});

// Dependencies
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();

builder.Services.AddApiAuthentication(builder.Configuration);
builder.Services.AddLogging();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();