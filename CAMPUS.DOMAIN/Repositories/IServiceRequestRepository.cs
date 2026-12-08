using CAMPUS.DOMAIN.Entities;
using System;
namespace CAMPUS.DOMAIN.Repositories;

// The request repository, split per owner: this base (Person 1: dashboard queries),
// .Requests.cs (Person 3) and .Overview.cs (Person 4).
public partial interface IServiceRequestRepository
{
    /// <summary>Gets at most count requests, newest first, only for that reporter or team when given.</summary>
    Task<List<ServiceRequest>> GetLatestAsync(int count, int? reporterId, int? teamId);

    /// <summary>Counts the requests per status and the urgent unresolved ones, in the same scope as GetLatestAsync.</summary>
    Task<RequestCounts> CountAsync(int? reporterId, int? teamId);
}