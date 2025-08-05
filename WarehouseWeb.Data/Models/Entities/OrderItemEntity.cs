using WarehouseWeb.Data.Models.Entities.Base;

namespace WarehouseWeb.Data.Models.Entities;

public class OrderItemEntity : Entity
{
    public Guid OrderId { get; set; }
    public OrderEntity? Order { get; set; }
    
    public Guid ProductId { get; set; }
    public ProductEntity? Product { get; set; }
    
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}