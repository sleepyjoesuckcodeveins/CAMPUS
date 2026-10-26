using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL
{
    public class UserDal
    {

        private readonly CampusDbContext _context;

        public UserDal(CampusDbContext context)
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
    }
}
 