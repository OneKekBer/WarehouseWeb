using WarehouseWeb.Data.Models.Entities.Base;
using WarehouseWeb.Data.Models.ValueObjects;

namespace WarehouseWeb.Data.Models.Entities;

public class WarehouseEntity : Entity
{
    public string Name { get; set; } = string.Empty;
    public Capacity Capacity { get; set; } 
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = false;
    public Coordinates Coordinates { get; set; }

    public WarehouseEntity() { }
    
    private WarehouseEntity(
        Guid id, string name, Capacity capacity,
        string address, bool isActive, Coordinates coordinates)
    {
        Id = id;
        Name = name;
        Capacity = capacity;
        Address = address;
        IsActive = isActive;
        Coordinates = coordinates;
    }

    public static WarehouseEntity Create(Guid id, string name, Capacity capacity,
        string address, bool isActive, Coordinates coordinates)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Warehouse name cannot be empty");
        
        if(string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be empty");
        
        return new WarehouseEntity(id, name, capacity, address, isActive, coordinates);
    }
}