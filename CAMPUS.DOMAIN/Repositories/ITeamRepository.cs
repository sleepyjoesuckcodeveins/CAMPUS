using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.DOMAIN.Interfaces;

public interface ITeamRepository
{
    Task<List<Team>> GetAllAsync();
    Task<Team?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task<Team> AddAsync(Team team);
    Task<bool> UpdateNameAsync(int id, string name);
    Task<bool> DeleteAsync(int id);
    Task<bool> AddMemberAsync(int teamId, int userId);
    Task<bool> RemoveMemberAsync(int teamId, int userId);
    Task<List<User>> GetSupportUsersAsync();
}