namespace WarehouseWeb.Business.Dto;

public record CreateWarehouseRequest(string Name, int Weight,
    int Volume, string Address, bool IsActive, int Longitude, int Latitude);