namespace TechCommerce.Application.Dtos;

public record SignupRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateTime DateOfBirth
    );
