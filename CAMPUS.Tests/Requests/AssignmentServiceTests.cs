using CAMPUS.BLL.Common;
using CAMPUS.BLL.Notifications;
using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;
using Moq;
using static CAMPUS.Tests.Requests.RequestTestData;

namespace CAMPUS.Tests.Requests;

// Assigning a request to a support team (FR-06).
public class AssignmentServiceTests
{
    private readonly Mock<IServiceRequestRepository> _requests = new();
    private readonly Mock<ILookupRepository> _lookups = new();
    private readonly Mock<INotificationService> _notifications = new();
    private readonly AssignmentService _service;
    private readonly Team _plumbing = new() { Id = 3, Name = "Plumbing" };

    public AssignmentServiceTests()
    {
        _lookups.Setup(l => l.GetTeamAsync(3)).ReturnsAsync(_plumbing);
        _service = new AssignmentService(_requests.Object, _lookups.Object, _notifications.Object, new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task AssignAsync_OpenRequest_AssignsTeamSavesThenEmails()
    {
        // Arrange: remember the order of the calls, to check it saves before it e-mails.
        var request = OpenRequest();
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);
        var calls = new List<string>();
        _requests.Setup(r => r.UpdateAsync(request)).Callback(() => calls.Add("save"));
        _notifications.Setup(n => n.RequestAssignedAsync(request)).Callback(() => calls.Add("email"));

        // Act
        var result = await _service.AssignAsync(7, 3, Manager());

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(3, request.AssignedTeamId);
        Assert.Same(_plumbing, request.AssignedTeam);
        Assert.Equal(Now.UtcDateTime, request.AssignedAt);
        Assert.Equal(Now.UtcDateTime, request.UpdatedAt);
        Assert.Equal(new[] { "save", "email" }, calls);
    }

    [Fact]
    public async Task AssignAsync_AlreadyAssignedToOtherTeam_Reassigns()
    {
        // Arrange
        var request = OpenRequest();
        request.AssignedTeamId = 2;
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);

        // Act
        var result = await _service.AssignAsync(7, 3, Admin());

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(3, request.AssignedTeamId);
        _requests.Verify(r => r.UpdateAsync(request), Times.Once);
    }

    [Theory]
    [InlineData(Roles.Employee)]
    [InlineData(Roles.SupportTeam)]
    public async Task AssignAsync_EmployeeOrSupport_ReturnsForbidden(Roles role)
    {
        // Act
        var result = await _service.AssignAsync(7, 3, WithRole(role));

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _requests.Verify(r => r.UpdateAsync(It.IsAny<ServiceRequest>()), Times.Never);
        _notifications.Verify(n => n.RequestAssignedAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }

    [Fact]
    public async Task AssignAsync_RequestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ServiceRequest?)null);

        // Act
        var result = await _service.AssignAsync(99, 3, Manager());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.RequestNotFound, result.Error);
    }

    [Fact]
    public async Task AssignAsync_ResolvedRequest_ReturnsRequestAlreadyResolved()
    {
        // Arrange
        var request = OpenRequest();
        request.Status = RequestStatus.Resolved;
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);

        // Act
        var result = await _service.AssignAsync(7, 3, Manager());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.RequestAlreadyResolved, result.Error);
        _requests.Verify(r => r.UpdateAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }

    [Fact]
    public async Task AssignAsync_TeamDoesNotExist_ReturnsTeamNotFoundForTeamField()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());
        _lookups.Setup(l => l.GetTeamAsync(42)).ReturnsAsync((Team?)null);

        // Act
        var result = await _service.AssignAsync(7, 42, Manager());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.TeamNotFound, result.Error);
        Assert.Equal("TeamId", result.Field);
    }

    [Fact]
    public async Task AssignAsync_SameTeamAgain_ReturnsAlreadyAssignedAndSendsNoEmail()
    {
        // Arrange
        var request = OpenRequest();
        request.AssignedTeamId = 3;
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);

        // Act
        var result = await _service.AssignAsync(7, 3, Manager());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.AlreadyAssigned, result.Error);
        Assert.Equal("TeamId", result.Field);
        _requests.Verify(r => r.UpdateAsync(It.IsAny<ServiceRequest>()), Times.Never);
        _notifications.Verify(n => n.RequestAssignedAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }
}
