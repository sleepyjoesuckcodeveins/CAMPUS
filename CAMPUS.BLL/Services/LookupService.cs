using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.BLL.Services
{
    public class LookupService(ILookupRepository lookups) : ILookupService
    {
        private readonly ILookupRepository _lookups = lookups;

        public Task<List<Campus>> GetCampusesAsync() => _lookups.GetCampusesAsync();

        public Task<List<Category>> GetCategoriesAsync() => _lookups.GetCategoriesAsync();

        public Task<List<Team>> GetTeamsAsync() => _lookups.GetTeamsAsync();
    }
}
