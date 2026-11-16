namespace CAMPUS.DOMAIN.Entities
{
    public class ServiceRequestImage
    {
        public int Id { get; set; }

        public int ServiceRequestId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public byte[] ImageData { get; set; } = [];

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public ServiceRequest? ServiceRequest { get; set; }
    }
}