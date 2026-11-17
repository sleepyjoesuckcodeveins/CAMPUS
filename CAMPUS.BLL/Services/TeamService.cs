using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Interfaces;

namespace CAMPUS.BLL.Services
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public Task<List<Team>> GetAllAsync() =>
            _teamRepository.GetAllAsync();

        public async Task<Team> CreateTeamAsync(string name)
        {
            name = name?.Trim() ?? "";
            if (name.Length is 0 or > 100)
                throw new ArgumentException("Name is required (max 100 characters).");
            if (await _teamRepository.NameExistsAsync(name))
                throw new InvalidOperationException("A team with this name already exists.");

            return await _teamRepository.AddAsync(new Team { Name = name });
        }

        public async Task<bool> RenameTeamAsync(int teamId, string name)
        {
            name = name?.Trim() ?? "";
            if (name.Length is 0 or > 100)
                throw new ArgumentException("Name is required (max 100 characters).");
            if (await _teamRepository.NameExistsAsync(name, teamId))
                throw new InvalidOperationException("A team with this name already exists.");

            return await _teamRepository.UpdateNameAsync(teamId, name);
        }

        public Task<bool> DeleteTeamAsync(int teamId) =>
            _teamRepository.DeleteAsync(teamId);

        public Task<bool> AssignUserAsync(int teamId, int userId) =>
            _teamRepository.AddMemberAsync(teamId, userId);

        public Task<bool> RemoveUserAsync(int teamId, int userId) =>
            _teamRepository.RemoveMemberAsync(teamId, userId);
        public Task<List<User>> GetSupportUsersAsync() => _teamRepository.GetSupportUsersAsync();
    }

}