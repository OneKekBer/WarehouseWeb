namespace WarehouseWeb.Business.Common;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public IList<Category> SubCategories { get; set; }

    private Category(Guid id, string name, IList<Category> subCategories)
    {
        Id = id;
        Name = name;
        SubCategories = subCategories;
    }

    public static Category Create(Guid id, string name, IList<Category> subCategories)
    {
        return new Category(id, name, subCategories);
    }
}