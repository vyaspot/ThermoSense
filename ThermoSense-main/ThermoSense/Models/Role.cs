using System.ComponentModel.DataAnnotations;

namespace ThermoSense.Models;

public class Role
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }


    // navigation property
    public virtual ICollection<User> Users { get; set; } = [];
}
