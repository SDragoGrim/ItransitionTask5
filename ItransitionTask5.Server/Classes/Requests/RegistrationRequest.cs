using System.ComponentModel.DataAnnotations;

namespace ItransitionTask5.Server.Classes.Requests;

public record RegistrationRequest
{
    [Required, MaxLength(20)]
    public string Name { get; set; }

    [Required, MaxLength(20)]
    public string Surname { get; set; }

    [MaxLength(20)]
    public string? MiddleName { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    [Required, MinLength(1)] 
    public string Password { get; set; }
}
