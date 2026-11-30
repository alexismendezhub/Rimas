using System.ComponentModel.DataAnnotations;

namespace Rimas.Server.Models
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "First Name is required")]
        public string? GivenName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        public string? FamilyName { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "User Name is required")]
        public string? ConfirmPassword { get; set; }
    }
}
