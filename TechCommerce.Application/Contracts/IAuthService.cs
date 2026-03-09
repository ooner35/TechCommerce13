using TechCommerce.Application.Common;
using TechCommerce.Application.Dtos;

namespace TechCommerce.Application.Contracts;

public interface IAuthService
{
    Task<Result> SignupAsync(SignupRequest request);
    Task<Result<TokenModel>> LoginAsync(LoginRequest request);
    Task<Result<TokenModel>> RefreshAsync(TokenModel request);
    Task<Result> RevokeAsync(string userId);
}
