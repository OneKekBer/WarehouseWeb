using WarehouseWeb.Business.Common;
using WarehouseWeb.Data.Models.Entities;

namespace WarehouseWeb.Business.Mappers;

public static class CategoryMapper
{
    public static Category EntityToModel(CategoryEntity entity)
    {
        return Category.Create(entity.Id, entity.Name, []);
    }
}