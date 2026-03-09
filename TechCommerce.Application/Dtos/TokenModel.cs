namespace TechCommerce.Application.Dtos;

public record TokenModel(
    string AccessToken,
    string RefreshToken
    );
