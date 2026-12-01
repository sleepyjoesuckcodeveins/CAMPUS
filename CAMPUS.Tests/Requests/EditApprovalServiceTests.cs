using CAMPUS.BLL.Common;
using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;
using Moq;
using static CAMPUS.Tests.Requests.RequestTestData;

namespace CAMPUS.Tests.Requests;

// Editing a request with the facilities manager's permission: propose, approve and reject.
public class EditApprovalServiceTests
{
    private readonly Mock<IServiceRequestRepository> _requests = new();
    private readonly Mock<IRequestEditRepository> _edits = new();
    private readonly Mock<ILookupRepository> _lookups = new();
    private readonly EditApprovalService _service;

    public EditApprovalServiceTests()
    {
        // By default the chosen category and campus exist.
        _lookups.Setup(l => l.GetCategoryAsync(It.IsAny<int>())).ReturnsAsync(new Category { Id = 1 });
        _lookups.Setup(l => l.GetCampusAsync(It.IsAny<int>())).ReturnsAsync(new Campus { Id = 2 });

        _service = new EditApprovalService(_requests.Object, _edits.Object, _lookups.Object, new FixedTimeProvider(Now));
    }

    // A pending edit for the open request, proposed by the employee.
    private static RequestEdit PendingEdit(ServiceRequest request) => new()
    {
        Id = 20,
        ServiceRequestId = request.Id,
        ServiceRequest = request,
        Title = "Water leak near the stairs",
        Description = "Water is dripping near the stairs.",
        CategoryId = 3,
        CampusId = 2,
        Location = "De Lotus, north stairs",
        Priority = Priority.Low,
        Status = EditStatus.Pending,
        ProposedById = 1
    };

    // ---------- ProposeAsync ----------

    [Fact]
    public async Task ProposeAsync_ValidChanges_SavesPendingEditAndLeavesRequestUnchanged()
    {
        // Arrange
        var request = OpenRequest();
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);
        RequestEdit? saved = null;
        _edits.Setup(e => e.AddAsync(It.IsAny<RequestEdit>())).Callback<RequestEdit>(e => saved = e);
        var input = ValidInput();
        input.Title = "  Water leak near the stairs  ";

        // Act
        var result = await _service.ProposeAsync(7, input, Employee());

        // Assert
        Assert.True(result.Succeeded);
        Assert.NotNull(saved);
        Assert.Equal(7, saved!.ServiceRequestId);
        Assert.Equal("Water leak near the stairs", saved.Title);   // trimmed
        Assert.Equal(Priority.High, saved.Priority);
        Assert.Equal(EditStatus.Pending, saved.Status);
        Assert.Equal(1, saved.ProposedById);
        Assert.Equal(Now.UtcDateTime, saved.ProposedAt);
        Assert.Equal("Water leak in north hallway", request.Title); // the request itself didn't change
        _requests.Verify(r => r.UpdateAsync(It.IsAny<ServiceRequest>()), Times.Never);
    }

    [Fact]
    public async Task ProposeAsync_RequestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((ServiceRequest?)null);

        // Act
        var result = await _service.ProposeAsync(99, ValidInput(), Employee());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.RequestNotFound, result.Error);
        _edits.Verify(e => e.AddAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ProposeAsync_SomeoneElsesRequest_ReturnsForbidden()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());

        // Act
        var result = await _service.ProposeAsync(7, ValidInput(), Employee(id: 2));

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _edits.Verify(e => e.AddAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ProposeAsync_RequestAlreadyAssigned_ReturnsRequestLocked()
    {
        // Arrange
        var request = OpenRequest();
        request.AssignedTeamId = 2;
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(request);

        // Act
        var result = await _service.ProposeAsync(7, ValidInput(), Employee());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.RequestLocked, result.Error);
        _edits.Verify(e => e.AddAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ProposeAsync_EditAlreadyPending_ReturnsEditAlreadyPending()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());
        _edits.Setup(e => e.HasPendingAsync(7)).ReturnsAsync(true);

        // Act
        var result = await _service.ProposeAsync(7, ValidInput(), Employee());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.EditAlreadyPending, result.Error);
        _edits.Verify(e => e.AddAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ProposeAsync_EmptyTitle_ReturnsTitleRequiredForTitleField()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());
        var input = ValidInput();
        input.Title = "   ";

        // Act
        var result = await _service.ProposeAsync(7, input, Employee());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.TitleRequired, result.Error);
        Assert.Equal("Title", result.Field);
        _edits.Verify(e => e.AddAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ProposeAsync_CategoryDoesNotExist_ReturnsCategoryNotFound()
    {
        // Arrange
        _requests.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(OpenRequest());
        _lookups.Setup(l => l.GetCategoryAsync(It.IsAny<int>())).ReturnsAsync((Category?)null);

        // Act
        var result = await _service.ProposeAsync(7, ValidInput(), Employee());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.CategoryNotFound, result.Error);
        Assert.Equal("CategoryId", result.Field);
        _edits.Verify(e => e.AddAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    // ---------- GetPendingAsync ----------

    [Theory]
    [InlineData(Roles.FacilitiesManager)]
    [InlineData(Roles.Administrator)]
    public async Task GetPendingAsync_ManagerOrAdmin_ReturnsPendingEdits(Roles role)
    {
        // Arrange
        var pending = new List<RequestEdit> { PendingEdit(OpenRequest()) };
        _edits.Setup(e => e.GetPendingAsync()).ReturnsAsync(pending);

        // Act
        var result = await _service.GetPendingAsync(WithRole(role));

        // Assert
        Assert.True(result.Succeeded);
        Assert.Same(pending, result.Value);
    }

    [Theory]
    [InlineData(Roles.Employee)]
    [InlineData(Roles.SupportTeam)]
    public async Task GetPendingAsync_EmployeeOrSupport_ReturnsForbidden(Roles role)
    {
        // Act
        var result = await _service.GetPendingAsync(WithRole(role));

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _edits.Verify(e => e.GetPendingAsync(), Times.Never);
    }

    // ---------- ApproveAsync ----------

    [Fact]
    public async Task ApproveAsync_PendingEdit_CopiesValuesToRequestAndClosesEdit()
    {
        // Arrange
        var request = OpenRequest();
        var edit = PendingEdit(request);
        _edits.Setup(e => e.GetByIdAsync(20)).ReturnsAsync(edit);

        // Act
        var result = await _service.ApproveAsync(20, Manager());

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(edit.Title, request.Title);
        Assert.Equal(edit.Description, request.Description);
        Assert.Equal(3, request.CategoryId);
        Assert.Equal(2, request.CampusId);
        Assert.Equal(edit.Location, request.Location);
        Assert.Equal(Priority.Low, request.Priority);
        Assert.Equal(Now.UtcDateTime, request.UpdatedAt);
        Assert.Equal(EditStatus.Approved, edit.Status);
        Assert.Equal(3, edit.ReviewedById);
        Assert.Equal(Now.UtcDateTime, edit.ReviewedAt);
        _edits.Verify(e => e.UpdateAsync(edit), Times.Once);
    }

    [Fact]
    public async Task ApproveAsync_Employee_ReturnsForbiddenAndChangesNothing()
    {
        // Arrange
        var request = OpenRequest();
        _edits.Setup(e => e.GetByIdAsync(20)).ReturnsAsync(PendingEdit(request));

        // Act
        var result = await _service.ApproveAsync(20, Employee());

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        Assert.Equal("Water leak in north hallway", request.Title);
        _edits.Verify(e => e.UpdateAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_EditDoesNotExist_ReturnsEditNotFound()
    {
        // Arrange
        _edits.Setup(e => e.GetByIdAsync(99)).ReturnsAsync((RequestEdit?)null);

        // Act
        var result = await _service.ApproveAsync(99, Manager());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.EditNotFound, result.Error);
    }

    [Fact]
    public async Task ApproveAsync_EditAlreadyHandled_ReturnsEditNotFound()
    {
        // Arrange: a second click on an edit that was already approved.
        var edit = PendingEdit(OpenRequest());
        edit.Status = EditStatus.Approved;
        _edits.Setup(e => e.GetByIdAsync(20)).ReturnsAsync(edit);

        // Act
        var result = await _service.ApproveAsync(20, Manager());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.EditNotFound, result.Error);
        _edits.Verify(e => e.UpdateAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_RequestAssignedInTheMeantime_ReturnsEditCannotBeApplied()
    {
        // Arrange
        var request = OpenRequest();
        request.AssignedTeamId = 2;
        var edit = PendingEdit(request);
        _edits.Setup(e => e.GetByIdAsync(20)).ReturnsAsync(edit);

        // Act
        var result = await _service.ApproveAsync(20, Manager());

        // Assert
        Assert.Equal(ResultKind.Invalid, result.Kind);
        Assert.Equal(Messages.EditCannotBeApplied, result.Error);
        Assert.Equal("Water leak in north hallway", request.Title);
        Assert.Equal(EditStatus.Pending, edit.Status);
        _edits.Verify(e => e.UpdateAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    // ---------- RejectAsync ----------

    [Fact]
    public async Task RejectAsync_PendingEdit_ClosesEditAndLeavesRequestUnchanged()
    {
        // Arrange
        var request = OpenRequest();
        var edit = PendingEdit(request);
        _edits.Setup(e => e.GetByIdAsync(20)).ReturnsAsync(edit);

        // Act
        var result = await _service.RejectAsync(20, Admin());

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(EditStatus.Rejected, edit.Status);
        Assert.Equal(6, edit.ReviewedById);
        Assert.Equal(Now.UtcDateTime, edit.ReviewedAt);
        Assert.Equal("Water leak in north hallway", request.Title);
        Assert.Equal(Priority.Urgent, request.Priority);
        _edits.Verify(e => e.UpdateAsync(edit), Times.Once);
    }

    [Fact]
    public async Task RejectAsync_SupportMember_ReturnsForbidden()
    {
        // Act
        var result = await _service.RejectAsync(20, Support());

        // Assert
        Assert.Equal(ResultKind.Forbidden, result.Kind);
        _edits.Verify(e => e.UpdateAsync(It.IsAny<RequestEdit>()), Times.Never);
    }

    [Fact]
    public async Task RejectAsync_EditAlreadyHandled_ReturnsEditNotFound()
    {
        // Arrange
        var edit = PendingEdit(OpenRequest());
        edit.Status = EditStatus.Rejected;
        _edits.Setup(e => e.GetByIdAsync(20)).ReturnsAsync(edit);

        // Act
        var result = await _service.RejectAsync(20, Manager());

        // Assert
        Assert.Equal(ResultKind.NotFound, result.Kind);
        Assert.Equal(Messages.EditNotFound, result.Error);
        _edits.Verify(e => e.UpdateAsync(It.IsAny<RequestEdit>()), Times.Never);
    }
}
