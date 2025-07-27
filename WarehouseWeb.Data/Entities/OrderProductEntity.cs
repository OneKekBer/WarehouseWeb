using WarehouseWeb.Data.Entities.Base;

namespace WarehouseWeb.Data.Entities;

public class OrderProductEntity : Entity
{
    public Guid ProductId { get; set; }
    public Guid OrderId { get; set; }
    public int Quantity { get; set; }
    public int WholeWeight { get; set; }
    public int WholeVolume { get; set; }
}