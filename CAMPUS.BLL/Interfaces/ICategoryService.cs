using CAMPUS.BLL.Common;
using CAMPUS.DOMAIN.Entities;

namespace CAMPUS.BLL.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<ServiceResult<Category>> GetAsync(int id, User actor);
        Task<ServiceResult<Category>> CreateAsync(string? name, User actor);
        Task<ServiceResult> RenameAsync(int id, string? name, User actor);
        Task<ServiceResult> DeleteAsync(int id, User actor);
    }
}