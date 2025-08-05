using WarehouseWeb.Business.Common.Exceptions;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Data.Models.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task AddCategory(string name, Guid parentId)
    {
        var categoryEntities = await _categoryRepository.GetById(parentId);
        if(categoryEntities is null) throw new CategoryException($"Parent category with id:{parentId} doesn't exist");
        await _categoryRepository.Add(CategoryEntity.Create(Guid.NewGuid(), name, parentId));
    }
    
    
}