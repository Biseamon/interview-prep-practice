using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

/// <summary>
/// Refresh token for JWT authentication.
///
/// INTERVIEW CONCEPT: JWT + Refresh Token Flow
/// 1. Access token: Short-lived (15-30 min), stored in memory
/// 2. Refresh token: Long-lived (days/weeks), stored in HttpOnly cookie
/// 3. When access token expires, use refresh token to get new pair
/// 4. Revoke refresh token on logout or security concern
/// </summary>
public class RefreshToken : BaseEntity
{
    public string Token { get; private set; } = null!;
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? ReplacedByToken { get; private set; }

    // Foreign key
    public Guid UserId { get; private set; }
    public User User { get; private set; } = null!;

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string token, DateTime expiresAt)
    {
        return new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = expiresAt
        };
    }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsExpired;

    public void Revoke(string? replacedByToken = null)
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
        ReplacedByToken = replacedByToken;
    }
}
