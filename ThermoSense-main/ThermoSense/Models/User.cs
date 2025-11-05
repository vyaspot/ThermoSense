using System.ComponentModel.DataAnnotations;

namespace ThermoSense.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;


    // navigation property
    [Required]
    public int RoleId { get; set; }
    public virtual Role Role { get; set; } = null!;
}
