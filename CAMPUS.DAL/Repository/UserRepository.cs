using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN;
using CAMPUS.DOMAIN.Interface;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL
{
    public class UserRepository : IUserRepository
    {

        private readonly CampusDbContext _context;

        public UserRepository(CampusDbContext context)
        {
            _context = context;
        }

        public Task<User?> GetUserByAuthIdAsync(string authId) =>
            _context.Users.FirstOrDefaultAsync(u => u.Auth0Id == authId);

        public Task<User?> GetUserByEmailAsync(string email) =>
            _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        public async Task<User> CreateUserAsync(string authId, string email, string name)
        {
            var user = new User
            {
                Auth0Id = authId,
                Email = email,
                Name = name,
                Role = Roles.Employee // Default role
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task LinkAuthIdAsync(User user, string authId)
        {
            user.Auth0Id = authId;
            await _context.SaveChangesAsync();
        }
        public Task<List<User>> GetByRoleAsync(Roles role) =>
            _context.Users
            .AsNoTracking()
            .Where(u => u.Role == role)
            .ToListAsync();

        public Task<List<User>> GetByTeamAsync(int teamId) =>
            _context.Users
                .AsNoTracking()
                .Where(u => u.TeamId == teamId)
                .ToListAsync();
    }
}

 