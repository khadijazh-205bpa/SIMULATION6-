using System.ComponentModel.DataAnnotations;

namespace Simulation6.ViewModels.Account
{
    public record LoginVM
    {
        [EmailAddress(ErrorMessage = "Email is valid")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
