using WarehouseWeb.Data.Entities.Base;

namespace WarehouseWeb.Data.Entities;

public class OrderEntity : Entity   
{
    public Guid DeliveryId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid WarehouseId { get; set; }
}