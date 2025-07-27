using WarehouseWeb.Data.Entities.Base;

namespace WarehouseWeb.Data.Entities;

public class CategoryEntity : Entity
{
    public string Name { get; set; }
    public Guid? ParentId { get; set; } = null;
}