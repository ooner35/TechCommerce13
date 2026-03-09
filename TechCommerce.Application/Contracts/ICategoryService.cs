using TechCommerce.Application.Common;
using TechCommerce.Application.Dtos;

namespace TechCommerce.Application.Contracts;

public interface ICategoryService
{
    Task<Result<CategoryResponse>> GetByIdAsync(Guid id);
    Task<Result<IEnumerable<CategoryResponse>>> GetAllAsync();
    Task<Result<CategoryResponse>> CreateAsync(CategoryCreateRequest request);
    Task<Result> UpdateAsync(CategoryUpdateRequest request);
    Task<Result> DeleteAsync(Guid id);
}
