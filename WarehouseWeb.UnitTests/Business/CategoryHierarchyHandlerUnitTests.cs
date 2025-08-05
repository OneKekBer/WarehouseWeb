using WarehouseWeb.Business.Other;
using WarehouseWeb.Data.Models.Entities;
using Xunit;

namespace WarehouseWeb.UnitTests.Business;

public class CategoryHierarchyHandlerUnitTests
{
    [Fact]
    public void CreateTree_ShouldBuildDeepAndWideCategoryTree()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var child1Id = Guid.NewGuid();
        var child2Id = Guid.NewGuid();
        var grandChild1Id = Guid.NewGuid();
        var grandChild2Id = Guid.NewGuid();
        var grandChild3Id = Guid.NewGuid();

        var categoriesEntities = new List<CategoryEntity>
        {
            CategoryEntity.Create(parentId, "Parent", null),
            CategoryEntity.Create(child1Id, "Child1", parentId),
            CategoryEntity.Create(child2Id, "Child2", parentId),
            CategoryEntity.Create(grandChild1Id, "GrandChild1", child1Id),
            CategoryEntity.Create(grandChild2Id, "GrandChild2", child1Id),
            CategoryEntity.Create(grandChild3Id, "GrandChild3", child2Id),
        };

        // Act
        var chh = new CategoryHierarchyHandler();
        var root = chh.CreateTree(categoriesEntities);

        // Assert
        Assert.NotNull(root);
        Assert.Single(root.SubCategories);

        var parent = root.SubCategories.First();
        Assert.Equal(parentId, parent.Id);
        Assert.Equal(2, parent.SubCategories.Count);

        var child1 = parent.SubCategories.First(c => c.Id == child1Id);
        var child2 = parent.SubCategories.First(c => c.Id == child2Id);

        Assert.Equal(2, child1.SubCategories.Count);
        Assert.Single(child2.SubCategories);

        Assert.Contains(child1.SubCategories, c => c.Id == grandChild1Id);
        Assert.Contains(child1.SubCategories, c => c.Id == grandChild2Id);
        Assert.Contains(child2.SubCategories, c => c.Id == grandChild3Id);
    }

    [Fact]
    public void GetCategoryByName_ReturnNodeCorrectly()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var childId = Guid.NewGuid();
        var grandChildId = Guid.NewGuid();

        var categoriesEntities = new List<CategoryEntity>
        {
            CategoryEntity.Create(parentId, "Parent", null),
            CategoryEntity.Create(childId, "Child", parentId),
            CategoryEntity.Create(grandChildId, "GrandChild", childId),
        };

        var chh = new CategoryHierarchyHandler();
        var root = chh.CreateTree(categoriesEntities);

        // Act
        var result = chh.GetCategoryByName(root, "GrandChild");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(grandChildId, result!.Id);
        Assert.Equal("GrandChild", result.Name);
    }
    
    [Fact]
    public void GetCategoryByName_CantFindNode()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var categoriesEntities = new List<CategoryEntity>
        {
            CategoryEntity.Create(parentId, "Parent", null),
        };

        var chh = new CategoryHierarchyHandler();
        var root = chh.CreateTree(categoriesEntities);

        // Act
        var result = chh.GetCategoryByName(root, "NonExistentName");

        // Assert
        Assert.Null(result);
    }
}