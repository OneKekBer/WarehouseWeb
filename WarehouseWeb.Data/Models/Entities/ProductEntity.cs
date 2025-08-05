using System.ComponentModel.DataAnnotations;
using WarehouseWeb.Data.Models.Entities.Base;

namespace WarehouseWeb.Data.Models.Entities;

public class ProductEntity : Entity
{
    [MaxLength(30)]
    public string Name { get; set; }
    public Guid CategoryId { get; set; }
    public int Price { get; set; }
    public int ItemWeight { get; set; }
    public int ItemVolume { get; set; }

    private ProductEntity(Guid id, string name, Guid categoryId, int price, int itemWeight, int itemVolume)
    {
        Id = id;
        Name = name;
        CategoryId = categoryId;
        Price = price;
        ItemWeight = itemWeight;
        ItemVolume = itemVolume;
    }

    public static ProductEntity Create(Guid id, string name, Guid categoryId, int price, int itemWeight, int itemVolume)
    {
        return new ProductEntity(id, name, categoryId, price, itemWeight, itemVolume);
    }
}