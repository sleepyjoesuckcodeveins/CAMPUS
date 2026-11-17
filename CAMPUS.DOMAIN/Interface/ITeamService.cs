using CAMPUS.DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.DOMAIN.Interfaces
{
    public interface ITeamService
    {
        Task<List<Team>> GetAllAsync();
        Task<Team> CreateTeamAsync(string name);
        Task<bool> RenameTeamAsync(int teamId, string name);
        Task<bool> DeleteTeamAsync(int teamId);
        Task<bool> AssignUserAsync(int teamId, int userId);
        Task<bool> RemoveUserAsync(int teamId, int userId);
        Task<List<User>> GetSupportUsersAsync();
    }
}