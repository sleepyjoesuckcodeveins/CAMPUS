using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Repositories
{
    public class CategoryRepository(CampusDbContext context) : ICategoryRepository
    {
        public async Task<List<Category>> GetAllAsync()
        {
            return await context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await context.Categories.FindAsync(id);
        }

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            return await context.Categories
                .AnyAsync(c => c.Name == name && c.Id != excludeId);
        }

        public async Task<bool> IsInUseAsync(int id)
        {
            return await context.ServiceRequests.AnyAsync(r => r.CategoryId == id);
        }

        public async Task AddAsync(Category category)
        {
            context.Categories.Add(category);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            context.Categories.Update(category);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Category category)
        {
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
        }
    }
}