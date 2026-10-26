using CAMPUS.DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.DOMAIN.Interface
{
    public interface ICurrentUserService
    {
        Task<User?> GetUserAsync();
    }
}
