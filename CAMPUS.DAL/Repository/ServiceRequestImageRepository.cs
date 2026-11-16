using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Repositories
{
    public class ServiceRequestImageRepository(CampusDbContext context) : IServiceRequestImageRepository
    {
        public async Task<ServiceRequestImage> AddAsync(ServiceRequestImage image)
        {
            context.ServiceRequestImages.Add(image);
            await context.SaveChangesAsync();
            return image;
        }

        public async Task<ServiceRequestImage?> GetByIdAsync(int id)
        {
            return await context.ServiceRequestImages.FindAsync(id);
        }

        public async Task<List<ServiceRequestImage>> GetByServiceRequestIdAsync(int serviceRequestId)
        {
            return await context.ServiceRequestImages
                .AsNoTracking()
                .Where(i => i.ServiceRequestId == serviceRequestId)
                .OrderBy(i => i.UploadedAt)
                .ToListAsync();
        }

        public async Task DeleteAsync(ServiceRequestImage image)
        {
            context.ServiceRequestImages.Remove(image);
            await context.SaveChangesAsync();
        }
    }
}