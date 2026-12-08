using CAMPUS.DOMAIN;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
namespace CAMPUS.BLL.Rules;

public static class AccessRules
{
    public static bool CanCreate(User actor)
    {
        return actor.Role == Roles.Employee
            || actor.Role == Roles.FacilitiesManager
            || actor.Role == Roles.SupportTeam
            || actor.Role == Roles.Administrator;
    }

    public static bool CanSeeAll(User actor)
    {
        return actor.Role == Roles.FacilitiesManager || actor.Role == Roles.Administrator;
    }

    public static bool CanAssign(User actor)
    {
        return actor.Role == Roles.FacilitiesManager || actor.Role == Roles.Administrator;
    }

    // Employees can't delete their requests; only facilities managers and administrators can.
    public static bool CanDelete(User actor)
    {
        return actor.Role == Roles.FacilitiesManager || actor.Role == Roles.Administrator;
    }

    // Approving or rejecting the changes an employee proposed for their request.
    public static bool CanApproveEdits(User actor)
    {
        return actor.Role == Roles.FacilitiesManager || actor.Role == Roles.Administrator;
    }

    public static bool CanView(ServiceRequest request, User actor)
    {
        if (CanSeeAll(actor))
            return true;

        if (request.ReporterId == actor.Id)
            return true;

        return actor.Role == Roles.SupportTeam
            && actor.TeamId.HasValue
            && actor.TeamId == request.AssignedTeamId;
    }

    public static bool CanChangeStatus(ServiceRequest request, User actor)
    {
        if (CanSeeAll(actor))
            return true;

        return actor.Role == Roles.SupportTeam
            && actor.TeamId.HasValue
            && actor.TeamId == request.AssignedTeamId;
    }
}
