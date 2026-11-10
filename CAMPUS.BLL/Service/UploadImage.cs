
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DAL;
using Microsoft.AspNetCore.Http;

namespace CAMPUS.BLL.Services
{
    public class UploadImage
    {
        private readonly ImageDal _imageDal;

        public UploadImage(ImageDal imageDal)
        {
            _imageDal = imageDal;
        }

        public async Task UploadImageAsync(
            int serviceRequestId,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new Exception("Please select an image.");

            if (file.Length > 5 * 1024 * 1024)
                throw new Exception("Image must be smaller than 5 MB.");

            var allowedTypes = new[]
            {
                "image/jpeg",
                "image/png"
            };

            if (!allowedTypes.Contains(file.ContentType))
                throw new Exception("Only JPG and PNG images are allowed.");

            using var memoryStream = new MemoryStream();

            await file.CopyToAsync(memoryStream);

            var image = new ImageEntity
            {
                ServiceRequestId = serviceRequestId,
                FileName = Path.GetFileName(file.FileName),
                ContentType = file.ContentType,
                ImageData = memoryStream.ToArray()
            };

            await _imageDal.AddAsync(image);
        }

        public async Task<ImageEntity?> GetImageAsync(int id)
        {
            return await _imageDal.GetByIdAsync(id);
        }
    }
}
