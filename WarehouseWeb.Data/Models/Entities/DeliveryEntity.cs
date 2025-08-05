using WarehouseWeb.Data.Models.Entities.Base;
using WarehouseWeb.Data.Models.Enums;

namespace WarehouseWeb.Data.Models.Entities;

public class DeliveryEntity : Entity
{
    public DeliveryType Type { get; set; }
    public DeliveryStatus Status { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime PlannedDeliveryDate { get; set; }
    
    public Guid OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public DeliveryEntity() { }

    private DeliveryEntity(Guid id, DeliveryType deliveryType, DeliveryStatus status, 
        string deliveryAddress, DateTime plannedDeliveryDate, Guid orderId, OrderEntity? order)
    {
        Id = id;
        Type = deliveryType;
        Status = status;
        DeliveryAddress = deliveryAddress;
        PlannedDeliveryDate = plannedDeliveryDate;
        OrderId = orderId;
        Order = order;
    }

    public static DeliveryEntity Create(Guid id, DeliveryType deliveryType, DeliveryStatus status, 
        string deliveryAddress, DateTime plannedDeliveryDate, Guid orderId, OrderEntity? order)
    {
        return new DeliveryEntity(id, deliveryType, status, deliveryAddress, plannedDeliveryDate, orderId, order);
    }
}