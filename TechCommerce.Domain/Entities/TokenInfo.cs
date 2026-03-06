using TechCommerce.Domain.Common;

namespace TechCommerce.Domain.Entities;

public class TokenInfo
    : EntityBase
{
    public string Username { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTimeOffset ExpiredAt { get; set; }
}
