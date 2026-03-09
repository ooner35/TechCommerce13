using FluentValidation;
using TechCommerce.Application.Common;
using TechCommerce.Application.Contracts;
using TechCommerce.Application.Dtos;
using TechCommerce.Domain.Entities;
using TechCommerce.Persistence.Contracts;

namespace TechCommerce.Application.Features;

public class CategoryService(
    ICategoryRepository repository,
    IValidator<CategoryCreateRequest> createValidator,
    IValidator<CategoryUpdateRequest> updateValidator
    )
    : ICategoryService
{
    public async Task<Result<CategoryResponse>> CreateAsync(CategoryCreateRequest request)
    {
        var validationResult = await createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return Result<CategoryResponse>.Failure(
                string.Join(",", validationResult.Errors.Select(e => e.ErrorMessage))
                );
        try
        {
            var category = new Category
            {
                Name = request.Name,
                Description = request.Description
            };
            await repository.AddAsync(category);

            return Result<CategoryResponse>.Success(new(
                category.Id,
                category.Name,
                category.Description
                ));
        }
        catch (Exception ex)
        {
            return Result<CategoryResponse>.Failure(ex.Message);
        }
    }

    public async Task<Result> UpdateAsync(CategoryUpdateRequest request)
    {
        var validationResult = await updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return Result.Failure(
                string.Join(",", validationResult.Errors.Select(e => e.ErrorMessage))
                );
        try
        {
            var category = await repository.GetAsync(predicate: x => x.Id == request.Id);

            if (category is null)
                return Result.Failure("Category not found.");

            category.Name = request.Name;
            category.Description = request.Description;

            await repository.UpdateAsync(category);
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        try
        {
            var category = await repository.GetAsync(predicate: x => x.Id == id);

            if (category is null)
                return Result.Failure("Category not found.");

            await repository.DeleteAsync(category);
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<CategoryResponse>>> GetAllAsync()
    {
        try
        {
            var categories = await repository.GetListAsync();

            if (categories is null || !categories.Any())
                return Result<IEnumerable<CategoryResponse>>.Failure("Categories not found.");

            return Result<IEnumerable<CategoryResponse>>.Success(
                categories.Select(c => new CategoryResponse(
                    c.Id,
                    c.Name,
                    c.Description
                    ))
                );
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<CategoryResponse>>.Failure(ex.Message);
        }
    }

    public async Task<Result<CategoryResponse>> GetByIdAsync(Guid id)
    {
        try
        {
            var category = await repository.GetAsync(predicate: x => x.Id == id);

            if (category is null)
                return Result<CategoryResponse>.Failure("Category not found.");

            return Result<CategoryResponse>.Success(new(
                category.Id,
                category.Name,
                category.Description
                ));
        }
        catch (Exception ex)
        {
            return Result<CategoryResponse>.Failure(ex.Message);
        }
    }
}
