using CAMPUS.BLL.Models;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;

namespace CAMPUS.Tests.Requests;

// Shared test data for the request tests (Yahya): users per role, a request, valid input and a fixed clock.
internal static class RequestTestData
{
    // The fixed "now" every service sees in these tests.
    public static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-24T10:00:00Z");

    public static User Employee(int id = 1) => new() { Id = id, Name = "Emma de Vries", Role = Roles.Employee };
    public static User Manager() => new() { Id = 3, Name = "Alex Morgan", Role = Roles.FacilitiesManager };
    public static User Admin() => new() { Id = 6, Name = "Nora Visser", Role = Roles.Administrator };
    public static User Support(int? teamId = 2) => new() { Id = 4, Name = "Sam Bakker", Role = Roles.SupportTeam, TeamId = teamId };

    public static User WithRole(Roles role) => role switch
    {
        Roles.Employee => Employee(),
        Roles.FacilitiesManager => Manager(),
        Roles.SupportTeam => Support(),
        _ => Admin()
    };

    // An open, unassigned request of the employee with id 1.
    public static ServiceRequest OpenRequest(int id = 7) => new()
    {
        Id = id,
        Title = "Water leak in north hallway",
        Description = "Water is dripping from the ceiling.",
        CategoryId = 1,
        CampusId = 1,
        Location = "De Lotus, north hallway",
        Priority = Priority.Urgent,
        Status = RequestStatus.Open,
        ReporterId = 1
    };

    // Valid form input; a test changes only the field it's about.
    public static RequestInput ValidInput() => new()
    {
        Title = "Water leak near the stairs",
        Description = "Water is dripping from the ceiling near the north stairs.",
        CategoryId = 1,
        CampusId = 2,
        Location = "De Lotus, north stairs",
        Priority = Priority.High
    };
}

// A clock that always returns the same time, so tests can check CreatedAt, UpdatedAt and so on exactly.
internal sealed class FixedTimeProvider : TimeProvider
{
    private readonly DateTimeOffset _value;

    public FixedTimeProvider(DateTimeOffset value)
    {
        _value = value;
    }

    public override DateTimeOffset GetUtcNow() => _value;
}
