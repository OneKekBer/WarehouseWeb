using Microsoft.EntityFrameworkCore;
using WarehouseWeb.Business.Services;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Data;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories;
using WarehouseWeb.Data.Repositories.Interfaces;
using WarehouseWeb.Presentation.BackgroundServices;
using WarehouseWeb.Presentation.Middlewares;
using WarehouseWeb.Presentation.Other.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DatabaseContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("LocalDatabase"));
});

//Custom Dependencies
//repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
//services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();

//BackgroundServices
builder.Services.AddHostedService<ApplicationSeeder>();

// Other dependecies
builder.Services.AddLogging();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//identity
builder.Services.AddIdentity();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapIdentityApi<UserEntity>();

app.Run();