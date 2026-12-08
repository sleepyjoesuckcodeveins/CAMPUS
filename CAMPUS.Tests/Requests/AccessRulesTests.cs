using CAMPUS.BLL.Rules;
using CAMPUS.DOMAIN.Enums;
using static CAMPUS.Tests.Requests.RequestTestData;

namespace CAMPUS.Tests.Requests;

// Who may delete requests and approve edits.
public class AccessRulesTests
{
    [Theory]
    [InlineData(Roles.FacilitiesManager, true)]
    [InlineData(Roles.Administrator, true)]
    [InlineData(Roles.Employee, false)]
    [InlineData(Roles.SupportTeam, false)]
    public void CanDelete_PerRole_OnlyManagerAndAdmin(Roles role, bool expected)
    {
        // Act
        var result = AccessRules.CanDelete(WithRole(role));

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(Roles.FacilitiesManager, true)]
    [InlineData(Roles.Administrator, true)]
    [InlineData(Roles.Employee, false)]
    [InlineData(Roles.SupportTeam, false)]
    public void CanApproveEdits_PerRole_OnlyManagerAndAdmin(Roles role, bool expected)
    {
        // Act
        var result = AccessRules.CanApproveEdits(WithRole(role));

        // Assert
        Assert.Equal(expected, result);
    }
}
