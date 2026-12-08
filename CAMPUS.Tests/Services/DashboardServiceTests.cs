using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;
using Moq;

namespace CAMPUS.Tests.Services;

public class DashboardServiceTests
{
    private readonly Mock<IServiceRequestRepository> _requests = new();
    private readonly DashboardService _service;

    public DashboardServiceTests()
    {
        _requests.Setup(r => r.CountAsync(It.IsAny<int?>(), It.IsAny<int?>()))
            .ReturnsAsync(new RequestCounts { Open = 6, InProgress = 1, Resolved = 1, Urgent = 2 });
        _requests.Setup(r => r.GetLatestAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>()))
            .ReturnsAsync([new ServiceRequest { Id = 8 }]);
        _requests.Setup(r => r.CountByCampusAsync(It.IsAny<int?>(), It.IsAny<int?>()))
            .ReturnsAsync([new ChartPoint { Label = "Rotterdam", Count = 2 }, new ChartPoint { Label = "Eindhoven", Count = 1 }]);
        _requests.Setup(r => r.CountByCategoryAsync(It.IsAny<int?>(), It.IsAny<int?>()))
            .ReturnsAsync([new ChartPoint { Label = "Plumbing", Count = 2 }]);
        _service = new DashboardService(_requests.Object);
    }

    [Fact]
    public async Task GetAsync_Employee_UsesReporterScope()
    {
        // Arrange
        var emma = new User { Id = 1, Name = "Emma de Vries", Role = Roles.Employee };

        // Act
        await _service.GetAsync(emma);

        // Assert
        _requests.Verify(r => r.CountAsync(1, null), Times.Once);
        _requests.Verify(r => r.GetLatestAsync(5, 1, null), Times.Once);
    }

    [Fact]
    public async Task GetAsync_Support_UsesTeamScope()
    {
        // Arrange
        var sam = new User { Id = 4, Name = "Sam Bakker", Role = Roles.SupportTeam, TeamId = 2 };

        // Act
        await _service.GetAsync(sam);

        // Assert
        _requests.Verify(r => r.CountAsync(null, 2), Times.Once);
        _requests.Verify(r => r.GetLatestAsync(5, null, 2), Times.Once);
    }

    [Fact]
    public async Task GetAsync_SupportWithoutTeam_ReturnsZerosWithoutRepository()
    {
        // Arrange
        var tom = new User { Id = 7, Name = "Tom Smit", Role = Roles.SupportTeam, TeamId = null };

        // Act
        var stats = await _service.GetAsync(tom);

        // Assert
        Assert.Equal(0, stats.Counts.Open);
        Assert.Equal(0, stats.Counts.InProgress);
        Assert.Equal(0, stats.Counts.Resolved);
        Assert.Equal(0, stats.Counts.Urgent);
        Assert.Empty(stats.Latest);
        _requests.Verify(r => r.CountAsync(It.IsAny<int?>(), It.IsAny<int?>()), Times.Never);
        _requests.Verify(r => r.GetLatestAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>()), Times.Never);
        Assert.Empty(stats.ByCampus);
        Assert.Empty(stats.ByCategory);
        _requests.Verify(r => r.CountByCampusAsync(It.IsAny<int?>(), It.IsAny<int?>()), Times.Never);
        _requests.Verify(r => r.CountByCategoryAsync(It.IsAny<int?>(), It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task GetAsync_Manager_UsesAllRequests()
    {
        // Arrange
        var alex = new User { Id = 3, Name = "Alex Morgan", Role = Roles.FacilitiesManager };

        // Act
        var stats = await _service.GetAsync(alex);

        // Assert
        _requests.Verify(r => r.CountAsync(null, null), Times.Once);
        _requests.Verify(r => r.GetLatestAsync(5, null, null), Times.Once);
        Assert.Equal(6, stats.Counts.Open);
        Assert.Single(stats.Latest);
    }

    [Fact]
    public async Task GetAsync_Manager_FillsBothChartsForAllRequests()
    {
        // Arrange
        var alex = new User { Id = 3, Name = "Alex Morgan", Role = Roles.FacilitiesManager };

        // Act
        var stats = await _service.GetAsync(alex);

        // Assert
        _requests.Verify(r => r.CountByCampusAsync(null, null), Times.Once);
        _requests.Verify(r => r.CountByCategoryAsync(null, null), Times.Once);
        Assert.Equal(["Rotterdam", "Eindhoven"], stats.ByCampus.Select(p => p.Label));
        Assert.Equal(2, stats.ByCategory.Single().Count);
    }

    [Fact]
    public async Task GetAsync_Employee_ChartsUseReporterScope()
    {
        // Arrange
        var emma = new User { Id = 1, Name = "Emma de Vries", Role = Roles.Employee };

        // Act
        await _service.GetAsync(emma);

        // Assert
        _requests.Verify(r => r.CountByCampusAsync(1, null), Times.Once);
        _requests.Verify(r => r.CountByCategoryAsync(1, null), Times.Once);
    }

    [Fact]
    public async Task GetAsync_Support_ChartsUseTeamScope()
    {
        // Arrange
        var sam = new User { Id = 4, Name = "Sam Bakker", Role = Roles.SupportTeam, TeamId = 2 };

        // Act
        await _service.GetAsync(sam);

        // Assert
        _requests.Verify(r => r.CountByCampusAsync(null, 2), Times.Once);
        _requests.Verify(r => r.CountByCategoryAsync(null, 2), Times.Once);
    }
}
