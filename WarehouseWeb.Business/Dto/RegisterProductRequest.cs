namespace WarehouseWeb.Business.Dto;

public record RegisterProductRequest(string Name, Guid CategoryId, int Price, int ItemWeight, int ItemVolume);