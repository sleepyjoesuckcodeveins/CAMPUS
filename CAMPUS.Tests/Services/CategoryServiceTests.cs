using CAMPUS.BLL.Common;
using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;
using Moq;

namespace CAMPUS.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repo = new();
    private readonly CategoryService _service;

    private static readonly User Admin = new() { Id = 1, Name = "Nora", Role = Roles.Administrator };
    private static readonly User Employee = new() { Id = 2, Name = "Emma", Role = Roles.Employee };

    public CategoryServiceTests()
    {
        _service = new CategoryService(_repo.Object);
    }

    [Fact]
    public async Task Create_AsEmployee_IsForbidden()
    {
        var result = await _service.CreateAsync("Lighting", Employee);

        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _repo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_EmptyName_IsInvalid(string? name)
    {
        var result = await _service.CreateAsync(name, Admin);

        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.CategoryNameRequired, result.Error);
        Assert.Equal("Name", result.Field);
    }

    [Fact]
    public async Task Create_NameLongerThan100_IsInvalid()
    {
        var result = await _service.CreateAsync(new string('a', 101), Admin);

        Assert.Equal(Messages.CategoryNameTooLong, result.Error);
    }

    [Fact]
    public async Task Create_ExistingName_IsInvalid()
    {
        _repo.Setup(r => r.NameExistsAsync("Plumbing", null)).ReturnsAsync(true);

        var result = await _service.CreateAsync("Plumbing", Admin);

        Assert.Equal(Messages.CategoryNameExists, result.Error);
        _repo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task Create_ValidName_IsTrimmedAndSaved()
    {
        var result = await _service.CreateAsync("  Lighting  ", Admin);

        Assert.True(result.Succeeded);
        _repo.Verify(r => r.AddAsync(It.Is<Category>(c => c.Name == "Lighting")), Times.Once);
    }

    [Fact]
    public async Task Rename_UnknownCategory_IsNotFound()
    {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Category?)null);

        var result = await _service.RenameAsync(99, "Lights", Admin);

        Assert.Equal(ResultKind.NotFound, result.Kind);
    }

    [Fact]
    public async Task Rename_ToNameOfOtherCategory_IsInvalid()
    {
        _repo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new Category { Id = 5, Name = "Lighting" });
        _repo.Setup(r => r.NameExistsAsync("Plumbing", 5)).ReturnsAsync(true);

        var result = await _service.RenameAsync(5, "Plumbing", Admin);

        Assert.Equal(Messages.CategoryNameExists, result.Error);
        _repo.Verify(r => r.UpdateAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task Delete_CategoryStillInUse_IsInvalidAndNotDeleted()
    {
        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Category { Id = 1, Name = "Plumbing" });
        _repo.Setup(r => r.IsInUseAsync(1)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(1, Admin);

        Assert.Equal(Messages.CategoryInUse, result.Error);
        _repo.Verify(r => r.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task Delete_UnusedCategory_IsDeleted()
    {
        var category = new Category { Id = 9, Name = "Lighting" };
        _repo.Setup(r => r.GetByIdAsync(9)).ReturnsAsync(category);
        _repo.Setup(r => r.IsInUseAsync(9)).ReturnsAsync(false);

        var result = await _service.DeleteAsync(9, Admin);

        Assert.True(result.Succeeded);
        _repo.Verify(r => r.DeleteAsync(category), Times.Once);
    }
}