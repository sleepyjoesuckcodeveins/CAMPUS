using CAMPUS.DAL.Repositories;

namespace CAMPUS.DAL.Tests.Repositories;

// The seed data has 8 requests: Rotterdam has 2, the other six campuses have 1 each, and Plumbing has 2.
public class ServiceRequestRepositoryAnalyticsTests
{
    [Fact]
    public async Task CountByCampusAsync_AllRequests_RotterdamFirstAndEightInTotal()
    {
        // Arrange
        using var db = new SqliteDatabase();
        var repository = new ServiceRequestRepository(db.Context);

        // Act
        var points = await repository.CountByCampusAsync(null, null);

        // Assert
        Assert.Equal("Rotterdam", points.First().Label);
        Assert.Equal(2, points.First().Count);
        Assert.Equal(8, points.Sum(p => p.Count));
        Assert.Equal(7, points.Count);
    }

    [Fact]
    public async Task CountByCategoryAsync_AllRequests_PlumbingFirstAndNoEmptyCategories()
    {
        // Arrange
        using var db = new SqliteDatabase();
        var repository = new ServiceRequestRepository(db.Context);

        // Act
        var points = await repository.CountByCategoryAsync(null, null);

        // Assert
        Assert.Equal("Plumbing", points.First().Label);
        Assert.Equal(2, points.First().Count);
        Assert.DoesNotContain(points, p => p.Label == "Cleaning");
    }

    [Fact]
    public async Task CountByCampusAsync_EqualCounts_SortedByName()
    {
        // Arrange
        using var db = new SqliteDatabase();
        var repository = new ServiceRequestRepository(db.Context);

        // Act
        var points = await repository.CountByCampusAsync(null, null);

        // Assert
        Assert.Equal(
            ["Rotterdam", "Amstelveen", "Amsterdam", "Arnhem", "Eindhoven", "Groningen", "Maastricht"],
            points.Select(p => p.Label));
    }

    [Fact]
    public async Task CountByCategoryAsync_Reporter_OnlyTheirRequests()
    {
        // Arrange: reporter 1 has requests 1, 3, 5 and 7 (Plumbing twice, Climate, Electrical)
        using var db = new SqliteDatabase();
        var repository = new ServiceRequestRepository(db.Context);

        // Act
        var points = await repository.CountByCategoryAsync(1, null);

        // Assert
        Assert.Equal(4, points.Sum(p => p.Count));
        Assert.Equal(["Plumbing", "Climate", "Electrical"], points.Select(p => p.Label));
    }

    [Fact]
    public async Task CountByCampusAsync_Team_OnlyTheTeamsRequests()
    {
        // Arrange: team 2 has requests 2 (Rotterdam) and 4 (Eindhoven)
        using var db = new SqliteDatabase();
        var repository = new ServiceRequestRepository(db.Context);

        // Act
        var points = await repository.CountByCampusAsync(null, 2);

        // Assert
        Assert.Equal(["Eindhoven", "Rotterdam"], points.Select(p => p.Label));
        Assert.All(points, p => Assert.Equal(1, p.Count));
    }
}
