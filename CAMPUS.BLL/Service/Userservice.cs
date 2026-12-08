using CAMPUS.DAL;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;

namespace CAMPUS.BLL
{
    public class UserService
    {
        private readonly UserRepository _userDal;
        public UserService(UserRepository userDal)
        {
            _userDal = userDal;
        }
        public async Task<User> GetOrCreateAsync(string authId, string email, string name)
        {
            var user = await _userDal.GetUserByAuthIdAsync(authId);
            if (user != null) return user;

          
            if (!string.IsNullOrEmpty(email))
            {
                user = await _userDal.GetUserByEmailAsync(email);
                if (user != null)
                {
                    await _userDal.LinkAuthIdAsync(user, authId);
                    return user;
                }
            }

            return await _userDal.CreateUserAsync(authId, email, name);
        }

        public Task<User?> GetByAuthIdAsync(string authId) =>
        _userDal.GetUserByAuthIdAsync(authId);

    }
}