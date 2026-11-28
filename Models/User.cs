using System.ComponentModel.DataAnnotations;
namespace progassignment3.Models;
public class User
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [Required, MaxLength(254)] public string Email { get; set; } = "";
    [Required, MaxLength(254)] public string NormalizedEmail { get; set; } = "";
    [Required, MaxLength(30)] public string Phone { get; set; } = "";
    [Required, MaxLength(200)] public string Address { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
}
