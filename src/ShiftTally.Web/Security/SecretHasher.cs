using Microsoft.AspNetCore.Identity;

namespace ShiftTally.Web.Security;

/// <summary>Băm PIN và mật khẩu.</summary>
public sealed class SecretHasher
{
    private static readonly object NoUser = new();

    private readonly PasswordHasher<object> _hasher = new();
    private readonly string _unusedHash;

    public SecretHasher() => _unusedHash = Hash(Guid.NewGuid().ToString());

    public string Hash(string secret) => _hasher.HashPassword(NoUser, secret);

    public bool Verify(string hash, string secret) =>
        _hasher.VerifyHashedPassword(NoUser, hash, secret) is not PasswordVerificationResult.Failed;

    /// <summary>
    /// Tốn thời gian như kiểm tra thật khi tài khoản không tồn tại, để không đoán được tên nào có thật
    /// qua tốc độ trả lời.
    /// </summary>
    public void VerifyNothing(string secret) => Verify(_unusedHash, secret);
}
