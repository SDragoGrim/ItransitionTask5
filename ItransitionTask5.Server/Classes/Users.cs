namespace ItransitionTask5.Server.Classes;

public class User
{
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public User(
        int id,
        string name,
        string surname,
        string? middleName,
        string email,
        string password,
        DateTime? lastLoginAt,
        DateTime? confirmedAt,
        UserStatus status,
        string confirmToken,
        DateTime confirmTokenCreatedAt)
    {
        Id = id;
        Name = name;
        Surname = surname;
        MiddleName = middleName;
        Email = email;
        Password = password;
        LastLoginAt = lastLoginAt;
        ConfirmedAt = confirmedAt;
        Status = status;
        ConfirmToken = confirmToken;
        ConfirmTokenCreatedAt = confirmTokenCreatedAt;
    }

    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public required string? MiddleName { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public required UserStatus Status { get; set; }
    public required string ConfirmToken { get; set; }
    public required DateTime ConfirmTokenCreatedAt { get; set; }
    public string GetFio() => $"{Surname} {Name} {MiddleName}";
}

public enum UserStatus
{
    Unverified = 0,
    Active = 1,
    Blocked = 2
}


