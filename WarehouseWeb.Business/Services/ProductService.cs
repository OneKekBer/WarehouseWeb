using WarehouseWeb.Business.Common;
using WarehouseWeb.Business.Dto;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Business.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result> RegisterProduct(RegisterProductRequest request, 
        CancellationToken cancellationToken = default)
    {
        var searchingProduct = _productRepository.Get(request.Name, request.CategoryId, cancellationToken);

        if (searchingProduct is null)
            Result.Failure(Error.Conflict("RegisterNewProduct.ProductExists", "Product already exists"));

        var productEntity = ProductEntity.Create(Guid.NewGuid(), request.Name, 
            request.CategoryId, request.Price, request.ItemWeight, request.ItemVolume);
        
        await _productRepository.Add(productEntity, cancellationToken);
        
        return Result.Success();
    }
}