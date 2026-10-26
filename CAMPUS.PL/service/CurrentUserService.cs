using CAMPUS.BLL;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Interface;
using System.Security.Claims;

namespace CAMPUS.PL.service
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _http;
        private readonly UserService _users;
        private User? _cached;

        public CurrentUserService(IHttpContextAccessor http, UserService users)
        {
            _http = http;
            _users = users;
        }

        public async Task<User?> GetUserAsync()
        {
            if (_cached != null) return _cached;

            var authId = _http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (authId == null) return null;

            return _cached = await _users.GetByAuthIdAsync(authId);
        }
    }
}
