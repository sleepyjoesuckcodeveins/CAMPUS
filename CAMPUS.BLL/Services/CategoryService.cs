using CAMPUS.BLL.Common;
using CAMPUS.BLL.Interfaces;
using CAMPUS.DOMAIN;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Repositories;

namespace CAMPUS.BLL.Services
{
    // Managing categories (FR-10). Only the administrator may do this.
    public class CategoryService(ICategoryRepository repository) : ICategoryService
    {
        public const int MaxNameLength = 100;

        public Task<List<Category>> GetAllAsync() => repository.GetAllAsync();

        public async Task<ServiceResult<Category>> GetAsync(int id, User actor)
        {
            if (!IsAdmin(actor))
                return ServiceResult<Category>.Forbidden();

            var category = await repository.GetByIdAsync(id);
            if (category is null)
                return ServiceResult<Category>.NotFound(Messages.CategoryNotFound);

            return ServiceResult<Category>.Success(category);
        }

        public async Task<ServiceResult<Category>> CreateAsync(string? name, User actor)
        {
            if (!IsAdmin(actor))
                return ServiceResult<Category>.Forbidden();

            name = name?.Trim() ?? string.Empty;
            var error = await CheckNameAsync(name, null);
            if (error is not null)
                return ServiceResult<Category>.Invalid(error, nameof(Category.Name));

            var category = new Category { Name = name };
            await repository.AddAsync(category);
            return ServiceResult<Category>.Success(category);
        }

        public async Task<ServiceResult> RenameAsync(int id, string? name, User actor)
        {
            if (!IsAdmin(actor))
                return ServiceResult.Forbidden();

            var category = await repository.GetByIdAsync(id);
            if (category is null)
                return ServiceResult.NotFound(Messages.CategoryNotFound);

            name = name?.Trim() ?? string.Empty;
            var error = await CheckNameAsync(name, id);
            if (error is not null)
                return ServiceResult.Invalid(error, nameof(Category.Name));

            category.Name = name;
            await repository.UpdateAsync(category);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteAsync(int id, User actor)
        {
            if (!IsAdmin(actor))
                return ServiceResult.Forbidden();

            var category = await repository.GetByIdAsync(id);
            if (category is null)
                return ServiceResult.NotFound(Messages.CategoryNotFound);

            if (await repository.IsInUseAsync(id))
                return ServiceResult.Invalid(Messages.CategoryInUse);

            await repository.DeleteAsync(category);
            return ServiceResult.Success();
        }

        private static bool IsAdmin(User? actor) => actor?.Role == Roles.Administrator;

        // Returns an error text, or null when the name is fine.
        private async Task<string?> CheckNameAsync(string name, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Messages.CategoryNameRequired;

            if (name.Length > MaxNameLength)
                return Messages.CategoryNameTooLong;

            if (await repository.NameExistsAsync(name, excludeId))
                return Messages.CategoryNameExists;

            return null;
        }
    }
}