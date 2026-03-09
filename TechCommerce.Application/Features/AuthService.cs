using FluentValidation;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TechCommerce.Application.Common;
using TechCommerce.Application.Contracts;
using TechCommerce.Application.Dtos;
using TechCommerce.Domain.Entities;
using TechCommerce.Domain.Identity;
using TechCommerce.Persistence.Common;
using TechCommerce.Persistence.Contracts;

namespace TechCommerce.Application.Features;

public class AuthService(
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager,
    ITokenService tokenService,
    ITokenInfoRepository repository,
    IValidator<SignupRequest> signupValidator,
    IValidator<LoginRequest> loginValidator
    )
    : IAuthService
{
    public async Task<Result> SignupAsync(SignupRequest request)
    {
        try
        {
            var validationResult = await signupValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return Result.Failure(string.Join(",", validationResult.Errors.Select(e => e.ErrorMessage)));

            var existingUser = await userManager.FindByEmailAsync(request.Email);

            if (existingUser is not null)
                return Result.Failure("Email is already registered.");

            if (await roleManager.RoleExistsAsync(Roles.User) is false)
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(Roles.User));

                if (!roleResult.Succeeded)
                {
                    var errors = roleResult.Errors.Select(x => x.Description);

                    Console.WriteLine($"Failed to create user role. Errors: {string.Join(",", errors)}");

                    return Result.Failure($"Failed to create user role. Errors: {string.Join(",", errors)}");
                }
            }

            var user = new AppUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                UserName = $"{request.LastName.ToLower()}.{request.FirstName.ToLower()}",
                Email = request.Email,
                DateOfBirth = DateOnly.FromDateTime(request.DateOfBirth),
                CreatedAt = DateTimeOffset.Now,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            var userResult = await userManager.CreateAsync(user, request.Password);

            if (!userResult.Succeeded)
            {
                var errors = userResult.Errors.Select(x => x.Description);

                Console.WriteLine($"Failed to create user. Errors: {string.Join(",", errors)}");

                return Result.Failure($"Failed to create user. Errors: {string.Join(",", errors)}");
            }

            var userRoleResult = await userManager.AddToRoleAsync(user, Roles.User);

            if (!userRoleResult.Succeeded)
            {
                var errors = userRoleResult.Errors.Select(x => x.Description);

                Console.WriteLine($"Failed to assign user role. Errors: {string.Join(",", errors)}");

                return Result.Failure($"Failed to assign user role. Errors: {string.Join(",", errors)}");
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result<TokenModel>> LoginAsync(LoginRequest request)
    {
        try
        {
            var validationResult = await loginValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return Result<TokenModel>.Failure(string.Join(",", validationResult.Errors.Select(e => e.ErrorMessage)));

            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
                return Result<TokenModel>.Failure("Invalid credentials.");

            var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);

            if (!passwordValid)
                return Result<TokenModel>.Failure("Invalid credentials.");

            List<Claim> authClaims =
                [
                    new(ClaimTypes.Name, user.UserName),
                    new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                ];

            var userRoles = await userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
                authClaims.Add(new Claim(ClaimTypes.Role, role));

            var token = tokenService.GenerateAccessToken(authClaims);

            var refreshToken = tokenService.GenerateRefreshToken();

            var tokenInfo = await repository.GetAsync(predicate: x => x.Username == user.UserName);

            if (tokenInfo is null)
            {
                var ti = new TokenInfo
                {
                    Username = user.UserName,
                    RefreshToken = refreshToken,
                    ExpiredAt = DateTimeOffset.Now.AddDays(7)
                };
                await repository.AddAsync(ti);
            }
            else
            {
                tokenInfo.RefreshToken = refreshToken;
                tokenInfo.ExpiredAt = DateTimeOffset.Now.AddDays(7);           
                await repository.UpdateAsync(tokenInfo);
            }
            return Result<TokenModel>.Success(new(token, refreshToken));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return Result<TokenModel>.Failure("An error occured during login. " + ex.Message);
        }
    }

    public async Task<Result<TokenModel>> RefreshAsync(TokenModel request)
    {
        try
        {
            var principal = tokenService.GetPrincipalFromExpiredToken(request.AccessToken);

            var username = principal.Identity.Name;

            var tokenInfo = await repository.GetAsync(predicate: x => x.Username == username);

            if (tokenInfo is null || tokenInfo.RefreshToken != request.RefreshToken || tokenInfo.ExpiredAt <= DateTimeOffset.Now)
            {
                return Result<TokenModel>.Failure("Invalid refresh token. Please login again.");
            }

            var newAccessToken = tokenService.GenerateAccessToken(principal.Claims);
            var newRefreshToken = tokenService.GenerateRefreshToken();

            tokenInfo.RefreshToken = newRefreshToken;
            tokenInfo.ExpiredAt = DateTimeOffset.Now.AddDays(7);
            await repository.UpdateAsync(tokenInfo);

            return Result<TokenModel>.Success(new(newAccessToken, newRefreshToken));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return Result<TokenModel>.Failure("An error occured during token refresh. " + ex.Message);
        }
    }

    public async Task<Result> RevokeAsync(string userId)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);

            if(user is null)
                return Result.Failure("User not found.");

            var username = await userManager.GetUserNameAsync(user);

            var tokenInfo = await repository.GetAsync(predicate: x => x.Username == username);
            if (tokenInfo is null)
                return Result.Failure("User is not logged in.");

            tokenInfo.RefreshToken = string.Empty;
            tokenInfo.ExpiredAt = DateTimeOffset.Now;
            
            await repository.UpdateAsync(tokenInfo);
            return Result.Success();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return Result.Failure("An error occured during token revocation. " + ex.Message);
        }
    }
}
