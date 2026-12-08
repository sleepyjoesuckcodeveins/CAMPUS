using CAMPUS.BLL.Common;
using CAMPUS.BLL.Notifications;
using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;
using Moq;
using static CAMPUS.Tests.Requests.RequestTestData;

namespace CAMPUS.Tests.Requests;

// Reporting and my requests (FR-03, FR-04): create, view, permissions and delete.
public class RequestServiceTests
{
    private readonly Mock<IServiceRequestRepository> _requests = new();
    private readonly Mock<ILookupRepository> _lookups = new();
    private readonly Mock<INotificationService> _notifications = new();
    private readonly RequestService _service;

    public RequestServiceTests()
    {
        _lookups.Setup(l => l.GetCategoryAsync(It.IsAny<int>())).ReturnsAsync(new Category { Id = 1 });
        _lookups.Setup(l => l.GetCampusAsync(It.IsAny<int>())).ReturnsAsync(new Campus { Id = 2 });

        _service = new RequestService(_requests.Object, _lookups.Object, _notifications.Object, new FixedTimeProvider(Now));
    }

    // ---------- CreateAsync ----------

    [Fact]
    public async Task CreateAsync_ValidInput_SavesOpenRequestAndEmailsManagers()
    {
        // Arrange: the repository gives the new request id 9, like the database would.
        ServiceRequest? added = null;
        _requests.Setup(r => r.AddAsync(It.IsAny<ServiceRequest>()))
            .Callback<ServiceRequest>(r => { r.Id = 9; added = r; });
        var reloaded = new ServiceRequest { Id = 9 };
        _requests.Setup(r => r.GetByIdAsync(9)).ReturnsAsync(reloaded);
        var input = ValidInput();
        input.Location = "  De Lotus, north stairs  ";

        // Act
        var result = await _service.CreateAsync(input, Employee());

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(9, result.Value);
        Assert.NotNull(added);
        Assert.Equal(RequestStatus.Open, added!.Status);
        Assert.Equal(1, added.ReporterId);
        Assert.Equal("De Lotus, north stairs", added.Location);   // trimmed
        Assert.Equal(Now.UtcDateTime, added.CreatedAt);
        Assert.Null(added.AssignedTeamId);
        _notifications.Verify(n => n.RequestSubmittedAsync(reloaded), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DescriptionMissing_ReturnsDescriptionRequiredAndSavesNothing()
    {
        // Arrange
        var input = ValidInput();
        input.Description = "";

        // Act
        var result = await _service.CreateAsync(input, Employee());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.DescriptionRequired, result.Error);
        Assert.Equal("Description", result.Field);
        _requests.Verify(r => r.AddAsync(It.IsAny<ServiceRequest>()), Times.Never);
        _notifications.Verify(n => n.RequestSubmittedAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CampusDoesNotExist_ReturnsCampusNotFound()
    {
        // Arrange
        _lookups.Setup(l => l.GetCampusAsync(It.IsAny<int>())).ReturnsAsync((Campus?)null);

        // Act
        var result = await _service.CreateAsync(ValidInput(), Employee());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.CampusNotFound, result.Error);
        Assert.Equal("CampusId", result.Field);
        _requests.Verify(r => r.AddAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }

    // ---------- GetMineAsync ----------

    [Fact]
    public async Task GetMineAsync_Employee_ReturnsOwnRequests()
    {
        // Arrange
        var mine = new List<ServiceRequest> { OpenRequest() };
        _requests.Setup(r => r.GetByReporterAsync(1)).ReturnsAsync(mine);

        // Act
        var result = await _service.GetMineAsync(Employee());

        // Assert
        Assert.Same(mine, result);
    }

    // ---------- GetForViewAsync ----------

    [Fact]
    public async Task GetForViewAsync_Reporter_ReturnsRequest()
    {
        // Arrange
        var request = OpenRequest();
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);

        // Act
        var result = await _service.GetForViewAsync(7, Employee());

        // Assert
        Assert.True(result.Succeeded);
        Assert.Same(request, result.Value);
    }

    [Fact]
    public async Task GetForViewAsync_OtherEmployee_ReturnsForbidden()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());

        // Act
        var result = await _service.GetForViewAsync(7, Employee(id: 2));

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetForViewAsync_RequestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ServiceRequest?)null);

        // Act
        var result = await _service.GetForViewAsync(99, Manager());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.RequestNotFound, result.Error);
    }

    // ---------- GetPermissions ----------

    [Fact]
    public void GetPermissions_ReporterOfOpenUnassignedRequest_CanEditButNotDelete()
    {
        // Act
        var permissions = _service.GetPermissions(OpenRequest(), Employee());

        // Assert
        Assert.True(permissions.CanEdit);
        Assert.False(permissions.CanDelete);
        Assert.False(permissions.CanAssign);
    }

    [Fact]
    public void GetPermissions_ReporterOfAssignedRequest_CannotEdit()
    {
        // Arrange
        var request = OpenRequest();
        request.AssignedTeamId = 2;

        // Act
        var permissions = _service.GetPermissions(request, Employee());

        // Assert
        Assert.False(permissions.CanEdit);
    }

    [Fact]
    public void GetPermissions_Manager_CanDeleteAndAssignButNotEdit()
    {
        // Act
        var permissions = _service.GetPermissions(OpenRequest(), Manager());

        // Assert
        Assert.True(permissions.CanDelete);
        Assert.True(permissions.CanAssign);
        Assert.False(permissions.CanEdit);   // only the reporter may propose changes
    }

    [Fact]
    public void GetPermissions_ResolvedRequest_ManagerCannotAssign()
    {
        // Arrange
        var request = OpenRequest();
        request.Status = RequestStatus.Resolved;

        // Act
        var permissions = _service.GetPermissions(request, Manager());

        // Assert
        Assert.False(permissions.CanAssign);
        Assert.False(permissions.CanComment);
    }

    // ---------- DeleteAsync ----------

    [Theory]
    [InlineData(Roles.FacilitiesManager)]
    [InlineData(Roles.Administrator)]
    public async Task DeleteAsync_ManagerOrAdmin_DeletesRequest(Roles role)
    {
        // Arrange
        var request = OpenRequest();
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);

        // Act
        var result = await _service.DeleteAsync(7, WithRole(role));

        // Assert
        Assert.True(result.Succeeded);
        _requests.Verify(r => r.DeleteAsync(request), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReporterIsEmployee_ReturnsForbidden()
    {
        // Arrange: even the employee's own open request can't be deleted by them.
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());

        // Act
        var result = await _service.DeleteAsync(7, Employee());

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _requests.Verify(r => r.DeleteAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RequestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ServiceRequest?)null);

        // Act
        var result = await _service.DeleteAsync(99, Manager());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.RequestNotFound, result.Error);
        _requests.Verify(r => r.DeleteAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }
}
