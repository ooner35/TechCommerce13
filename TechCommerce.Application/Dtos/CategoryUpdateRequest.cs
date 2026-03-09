namespace TechCommerce.Application.Dtos;

public record CategoryUpdateRequest(
    Guid Id,
    string Name,
    string Description
    );
