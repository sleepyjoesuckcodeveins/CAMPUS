using CAMPUS.DAL.Repositories;
using CAMPUS.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Tests.Repositories;

public class CategoryRepositoryTests
{
    [Fact]
    public async Task IsInUse_CategoryUsedByRequests_ReturnsTrue()
    {
        using var db = new SqliteDatabase();
        var repo = new CategoryRepository(db.Context);
        var usedId = await db.Context.ServiceRequests.Select(r => r.CategoryId).FirstAsync();

        Assert.True(await repo.IsInUseAsync(usedId));
    }

    [Fact]
    public async Task IsInUse_NewCategory_ReturnsFalse()
    {
        using var db = new SqliteDatabase();
        var repo = new CategoryRepository(db.Context);
        var category = new Category { Name = "Lighting" };
        await repo.AddAsync(category);

        Assert.False(await repo.IsInUseAsync(category.Id));
    }

    [Fact]
    public async Task NameExists_ChecksOtherCategoriesOnly()
    {
        using var db = new SqliteDatabase();
        var repo = new CategoryRepository(db.Context);
        var existing = await db.Context.Categories.FirstAsync();

        Assert.True(await repo.NameExistsAsync(existing.Name));
        Assert.False(await repo.NameExistsAsync(existing.Name, existing.Id));
    }

    [Fact]
    public async Task Add_ThenGetAll_ContainsNewCategory()
    {
        using var db = new SqliteDatabase();
        var repo = new CategoryRepository(db.Context);

        await repo.AddAsync(new Category { Name = "Lighting" });
        var all = await repo.GetAllAsync();

        Assert.Contains(all, c => c.Name == "Lighting");
    }
}