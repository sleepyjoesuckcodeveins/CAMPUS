using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.DOMAIN.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetUserByAuthIdAsync(string authId);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> CreateUserAsync(string authId, string email, string name);
        Task LinkAuthIdAsync(User user, string authId);

        // for the e-mail notifications
        Task<List<User>> GetByRoleAsync(Roles role);
        Task<List<User>> GetByTeamAsync(int teamId);
    }
}

