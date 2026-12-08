using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Interfaces;
using CAMPUS.DOMAIN.Enums;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Repositories;

public class TeamRepository(CampusDbContext db) : ITeamRepository
{
    public Task<List<Team>> GetAllAsync() =>
        db.Teams.AsNoTracking()
            .Include(t => t.Members)
            .OrderBy(t => t.Name)
            .ToListAsync();

    public Task<Team?> GetByIdAsync(int id) =>
        db.Teams.AsNoTracking()
            .Include(t => t.Members)
            .FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        db.Teams.AnyAsync(t => t.Name == name && t.Id != excludeId);

    public async Task<Team> AddAsync(Team team)
    {
        db.Teams.Add(team);
        await db.SaveChangesAsync();
        return team; // Id is filled in here
    }

    public async Task<bool> UpdateNameAsync(int id, string name)
    {
        var team = await db.Teams.FindAsync(id);
        if (team is null) return false;

        team.Name = name;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var team = await db.Teams.FindAsync(id);
        if (team is null) return false;

        // SetNull rules clear User.TeamId and ServiceRequest.AssignedTeamId
        db.Teams.Remove(team);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddMemberAsync(int teamId, int userId)
    {
        if (!await db.Teams.AnyAsync(t => t.Id == teamId)) return false;

        var user = await db.Users.FindAsync(userId);
        if (user is null) return false;

        user.TeamId = teamId;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveMemberAsync(int teamId, int userId)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.TeamId == teamId);
        if (user is null) return false;

        user.TeamId = null;
        await db.SaveChangesAsync();
        return true;
    }
    public Task<List<User>> GetSupportUsersAsync() =>
    db.Users.AsNoTracking()
        .Where(u => u.Role == Roles.SupportTeam)
        .OrderBy(u => u.Name)
        .ToListAsync(); 
}