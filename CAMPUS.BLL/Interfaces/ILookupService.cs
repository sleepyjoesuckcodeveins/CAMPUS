using CAMPUS.DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.BLL.Interfaces
{
    public interface ILookupService
    {
        /// <summary>Gets all campuses for the campus dropdown.</summary>
        Task<List<Campus>> GetCampusesAsync();

        /// <summary>Gets all categories for the category dropdown.</summary>
        Task<List<Category>> GetCategoriesAsync();

        /// <summary>Gets all support teams for the team dropdown.</summary>
        Task<List<Team>> GetTeamsAsync();
    }
}
