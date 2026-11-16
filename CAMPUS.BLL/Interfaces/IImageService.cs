using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.BLL.Interfaces
{
    public interface IImageService
    {
        string? Validate(string contentType, long size);
        Task UploadAsync(int serviceRequestId, string fileName, string contentType, byte[] data);
        Task<ServiceRequestImage?> GetAsync(int id);
        Task<List<ServiceRequestImage>> GetForRequestAsync(int serviceRequestId);
    }
}