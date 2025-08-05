using WarehouseWeb.Data.Models.Entities.Base;

namespace WarehouseWeb.Data.Models.Entities;

public class OrderEntity : Entity   
{
    public Guid DeliveryId { get; set; }
    public DeliveryEntity? Delivery { get; set; }
    
    public Guid CustomerId { get; set; }
    public UserEntity? Customer { get; set; }
    
    public Guid WarehouseId { get; set; }
    public WarehouseEntity? Warehouse { get; set; }
    
    public IList<OrderItemEntity> OrderItems { get; set; } = [];
    
}