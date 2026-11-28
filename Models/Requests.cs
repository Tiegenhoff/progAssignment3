using System.ComponentModel.DataAnnotations;
namespace progassignment3.Models;
public class SignUpRequest
{
    [Required, StringLength(100), RegularExpression(@".*\S.*", ErrorMessage = "Name is required")] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(30), RegularExpression(@"^[+0-9() .-]{7,30}$", ErrorMessage = "Enter a valid phone number")] public string Phone { get; set; } = "";
    [Required, StringLength(200), RegularExpression(@".*\S.*", ErrorMessage = "Address is required")] public string Address { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 8)] public string Password { get; set; } = "";
}
public class SignInRequest
{
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(128)] public string Password { get; set; } = "";
}
