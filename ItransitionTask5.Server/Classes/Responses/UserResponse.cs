using System.Xml.Linq;

namespace ItransitionTask5.Server.Classes.Responses;

public class UserResponse
{
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public UserResponse(
        string name,
        string surname,
        string? middleName,
        string email,
        DateTime? lastLoginAt,
        UserStatus status)
    {
        FullName = $"{surname} {name} {middleName}";
        Email = email;
        LastLoginAt = lastLoginAt;
        Status = status;
    }

    public required string FullName { get; set; }
    public required string Email { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public required UserStatus Status { get; set; }
}