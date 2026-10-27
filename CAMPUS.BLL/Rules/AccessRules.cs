using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.BLL.Rules
{
    public static class AccessRules
    {
        private static bool IsManagerOrAdmin(User actor)
        {
            return actor.Role == Roles.FacilitiesManager
                || actor.Role == Roles.Administrator;
        }

        private static bool IsAssignedTeamMember(ServiceRequest request, User actor)
        {
            return actor.Role == Roles.SupportTeam
                && request.AssignedTeamId != null
                && request.AssignedTeamId == actor.TeamId;
        }
        public static bool CanCreate(User actor)
        {
            return actor.Role == Roles.Employee;
        }
        public static bool CanView(ServiceRequest request, User actor)
        {
            return request.ReporterId == actor.Id
                || IsManagerOrAdmin(actor)
                || IsAssignedTeamMember(request, actor);
        }
        public static bool CanAssign(User actor)
        {
            return IsManagerOrAdmin(actor);
        }
        public static bool CanChangeStatus(ServiceRequest request, User actor)
        {
            return IsManagerOrAdmin(actor) || IsAssignedTeamMember(request, actor);
        }
    }
}
