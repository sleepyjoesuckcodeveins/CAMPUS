using CAMPUS.BLL.Common;
using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;
using Moq;
using static CAMPUS.Tests.Requests.RequestTestData;

namespace CAMPUS.Tests.Requests;

// The request lists (FR-05): all requests for managers, the team's requests for support.
public class OverviewServiceTests
{
    private readonly Mock<IServiceRequestRepository> _requests = new();
    private readonly OverviewService _service;

    public OverviewServiceTests()
    {
        _service = new OverviewService(_requests.Object);
    }

    // ---------- GetAllAsync ----------

    [Theory]
    [InlineData(Roles.FacilitiesManager)]
    [InlineData(Roles.Administrator)]
    public async Task GetAllAsync_ManagerOrAdmin_ReturnsRequestsWithFilters(Roles role)
    {
        // Arrange
        var list = new List<ServiceRequest> { OpenRequest() };
        _requests.Setup(r => r.GetAllAsync(RequestStatus.Open, 2)).ReturnsAsync(list);

        // Act
        var result = await _service.GetAllAsync(RequestStatus.Open, 2, WithRole(role));

        // Assert
        Assert.True(result.Succeeded);
        Assert.Same(list, result.Value);
        _requests.Verify(r => r.GetAllAsync(RequestStatus.Open, 2), Times.Once);
    }

    [Theory]
    [InlineData(Roles.Employee)]
    [InlineData(Roles.SupportTeam)]
    public async Task GetAllAsync_EmployeeOrSupport_ReturnsForbidden(Roles role)
    {
        // Act
        var result = await _service.GetAllAsync(null, null, WithRole(role));

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _requests.Verify(r => r.GetAllAsync(It.IsAny<RequestStatus?>(), It.IsAny<int?>()), Times.Never);
    }

    // ---------- GetAssignedAsync ----------

    [Fact]
    public async Task GetAssignedAsync_SupportWithTeam_ReturnsTeamRequests()
    {
        // Arrange
        var list = new List<ServiceRequest> { OpenRequest() };
        _requests.Setup(r => r.GetByTeamAsync(2, null)).ReturnsAsync(list);

        // Act
        var result = await _service.GetAssignedAsync(null, Support(teamId: 2));

        // Assert
        Assert.True(result.Succeeded);
        Assert.Same(list, result.Value);
    }

    [Fact]
    public async Task GetAssignedAsync_SupportWithoutTeam_ReturnsEmptyListWithoutQuery()
    {
        // Act
        var result = await _service.GetAssignedAsync(null, Support(teamId: null));

        // Assert
        Assert.True(result.Succeeded);
        Assert.Empty(result.Value!);
        _requests.Verify(r => r.GetByTeamAsync(It.IsAny<int>(), It.IsAny<RequestStatus?>()), Times.Never);
    }

    [Fact]
    public async Task GetAssignedAsync_Manager_ReturnsForbidden()
    {
        // Act
        var result = await _service.GetAssignedAsync(null, Manager());

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
    }
}
