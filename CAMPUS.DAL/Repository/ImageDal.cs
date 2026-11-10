using CAMPUS.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL
{
    public class ImageDal
    {
        private readonly CampusDbContext _context;
        public ImageDal(CampusDbContext context)
        {
            _context = context;
        }
        public async Task<ServiceRequestImage> AddImageAsync(ServiceRequestImage image)
        {
            _context.Add(image);
            await _context.SaveChangesAsync();
            return image;
        }
        public async Task<ServiceRequestImage?> GetImageByIdAsync(int id)
        {
            return await _context.Set<ServiceRequestImage>().FindAsync(id);
        }
        public async Task<List<ServiceRequestImage>> GetImagesByServiceRequestIdAsync(int serviceRequestId)
        {
            return await _context.Set<ServiceRequestImage>()
                .Where(img => img.ServiceRequestId == serviceRequestId)
                .ToListAsync();
        }
        public async Task DeleteImageAsync(ServiceRequestImage image)
        {
            _context.Remove(image);
            await _context.SaveChangesAsync();
        }
    }
}