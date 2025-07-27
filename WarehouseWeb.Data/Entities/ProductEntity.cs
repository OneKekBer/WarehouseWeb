using WarehouseWeb.Data.Entities.Base;

namespace WarehouseWeb.Data.Entities;

public class ProductEntity : Entity
{
    public string Name { get; set; }
    public Guid CategoryId { get; set; }
    public int Price { get; set; }
    public int ItemWeight { get; set; }
    public int ItemVolume { get; set; }
}