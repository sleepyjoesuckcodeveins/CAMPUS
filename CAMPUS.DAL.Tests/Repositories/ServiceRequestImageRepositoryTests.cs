using CAMPUS.DAL.Repositories;
using CAMPUS.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAMPUS.DAL.Tests.Repositories;

public class ServiceRequestImageRepositoryTests
{
    private static ServiceRequestImage Photo(int requestId) => new()
    {
        ServiceRequestId = requestId,
        FileName = "photo.png",
        ContentType = "image/png",
        ImageData = [1, 2, 3]
    };

    [Fact]
    public async Task GetByServiceRequestId_ReturnsOnlyThatRequestsPhotos()
    {
        using var db = new SqliteDatabase();
        var repo = new ServiceRequestImageRepository(db.Context);
        var ids = await db.Context.ServiceRequests.Select(r => r.Id).Take(2).ToListAsync();

        await repo.AddAsync(Photo(ids[0]));
        await repo.AddAsync(Photo(ids[0]));
        await repo.AddAsync(Photo(ids[1]));

        var photos = await repo.GetByServiceRequestIdAsync(ids[0]);

        Assert.Equal(2, photos.Count);
        Assert.All(photos, p => Assert.Equal(ids[0], p.ServiceRequestId));
    }

    [Fact]
    public async Task DeletingRequest_AlsoDeletesItsPhotos()
    {
        using var db = new SqliteDatabase();
        var repo = new ServiceRequestImageRepository(db.Context);
        var request = await db.Context.ServiceRequests.FirstAsync();
        await repo.AddAsync(Photo(request.Id));

        db.Context.ServiceRequests.Remove(request);
        await db.Context.SaveChangesAsync();

        Assert.False(await db.Context.ServiceRequestImages.AnyAsync(i => i.ServiceRequestId == request.Id));
    }
}