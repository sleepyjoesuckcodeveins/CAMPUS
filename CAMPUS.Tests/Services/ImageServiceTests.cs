using CAMPUS.BLL.Services;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Repositories;
using Moq;

namespace CAMPUS.Tests.Services;

public class ImageServiceTests
{
    private readonly Mock<IServiceRequestImageRepository> _repo = new();
    private readonly ImageService _service;

    public ImageServiceTests()
    {
        _service = new ImageService(_repo.Object);
    }

    [Fact]
    public async Task Upload_EmptyFile_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UploadAsync(1, "photo.jpg", "image/jpeg", []));
    }

    [Fact]
    public async Task Upload_FileBiggerThan5MB_Throws()
    {
        var tooBig = new byte[ImageService.MaxSizeInBytes + 1];

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UploadAsync(1, "photo.jpg", "image/jpeg", tooBig));
    }

    [Fact]
    public async Task Upload_Pdf_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UploadAsync(1, "file.pdf", "application/pdf", [1, 2, 3]));
    }

    [Fact]
    public async Task Upload_ValidJpg_IsSavedForTheRequest()
    {
        await _service.UploadAsync(7, "photo.jpg", "image/jpeg", [1, 2, 3]);

        _repo.Verify(r => r.AddAsync(It.Is<ServiceRequestImage>(i =>
            i.ServiceRequestId == 7 &&
            i.FileName == "photo.jpg" &&
            i.ContentType == "image/jpeg" &&
            i.ImageData.Length == 3)), Times.Once);
    }

    [Fact]
    public async Task Upload_InvalidFile_IsNotSaved()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UploadAsync(1, "file.pdf", "application/pdf", [1, 2, 3]));

        _repo.Verify(r => r.AddAsync(It.IsAny<ServiceRequestImage>()), Times.Never);
    }

    [Theory]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    public void Validate_JpgOrPng_HasNoError(string contentType)
    {
        Assert.Null(_service.Validate(contentType, 1000));
    }
}