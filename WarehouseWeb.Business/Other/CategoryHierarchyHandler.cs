using WarehouseWeb.Business.Common;
using WarehouseWeb.Business.Common.Exceptions;
using WarehouseWeb.Business.Common.Extensions;
using WarehouseWeb.Business.Mappers;
using WarehouseWeb.Data.Models.Entities;

namespace WarehouseWeb.Business.Other;

public class CategoryHierarchyHandler
{
    public Category? CreateTree(IList<CategoryEntity> categoriesEntities)
    {
        var dict = new Dictionary<Guid, Category>();
        var root = Category.Create(Guid.NewGuid(), "root", []);
        
        foreach (var categoryEntity in categoriesEntities)
        {
            dict[categoryEntity.Id] = CategoryMapper.EntityToModel(categoryEntity);
        }

        foreach (var entity in categoriesEntities)
        {
            var current = dict[entity.Id];
            if (entity.ParentId is null)
            {
                root.SubCategories.Add(current);
            }
            else if(dict.TryGetValue(entity.ParentId.Value, out var parent))
            {
                parent.SubCategories.Add(current);
            }
            else
            {
                throw new CategoryException($"Parent of {entity.Name} not found");
            }
        }
        
        return root;
    }
    
    public Category? GetCategoryByName(Category root, string name)
    {
        var queue = new Queue<Category>();
        queue.EnqueueRange(root.SubCategories);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if(current.Name == name) return current;
            queue.EnqueueRange(current.SubCategories);
        }
        
        return null;
    }
}