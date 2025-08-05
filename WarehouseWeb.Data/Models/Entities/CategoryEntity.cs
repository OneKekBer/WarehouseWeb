using WarehouseWeb.Data.Models.Entities.Base;

namespace WarehouseWeb.Data.Models.Entities;

public class CategoryEntity : Entity
{
    public string Name { get; set; }
    public Guid? ParentId { get; set; } = null;

    private CategoryEntity(Guid id, string name, Guid? parentId)
    {
        Id = id;
        Name = name;
        ParentId = parentId;
    }

    public static CategoryEntity Create(Guid id, string name, Guid? parentId)
    {
        return new CategoryEntity(id, name, parentId);
    }
}