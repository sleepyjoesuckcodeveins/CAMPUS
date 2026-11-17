using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.DOMAIN.Repositories
{
    public interface IServiceRequestImageRepository
    {
        Task<ServiceRequestImage> AddAsync(ServiceRequestImage image);
        Task<ServiceRequestImage?> GetByIdAsync(int id);
        Task<List<ServiceRequestImage>> GetByServiceRequestIdAsync(int serviceRequestId);
        Task DeleteAsync(ServiceRequestImage image);
    }
}