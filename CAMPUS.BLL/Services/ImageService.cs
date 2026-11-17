using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.BLL.Services
{
    public class ImageService(IServiceRequestImageRepository repository) : IImageService
    {
        public const int MaxSizeInBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedTypes = ["image/jpeg", "image/png"];

        public string? Validate(string contentType, long size)
        {
            if (size == 0)
                return "Please select an image.";

            if (size > MaxSizeInBytes)
                return "Image must be smaller than 5 MB.";

            if (!AllowedTypes.Contains(contentType))
                return "Only JPG and PNG images are allowed.";

            return null;
        }

        public async Task UploadAsync(int serviceRequestId, string fileName, string contentType, byte[] data)
        {
            var error = Validate(contentType, data?.Length ?? 0);
            if (error is not null)
                throw new ArgumentException(error);

            var image = new ServiceRequestImage
            {
                ServiceRequestId = serviceRequestId,
                FileName = Path.GetFileName(fileName),
                ContentType = contentType,
                ImageData = data!
            };

            await repository.AddAsync(image);
        }

        public Task<ServiceRequestImage?> GetAsync(int id) => repository.GetByIdAsync(id);

        public Task<List<ServiceRequestImage>> GetForRequestAsync(int serviceRequestId) =>
            repository.GetByServiceRequestIdAsync(serviceRequestId);
    }
}