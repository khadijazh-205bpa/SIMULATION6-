using System.ComponentModel.DataAnnotations;

namespace Simulation6.ViewModels.Account
{
    public record RegisterVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(20, ErrorMessage = "Name cannot exceed 20 characters")]
        [MinLength(3, ErrorMessage = "Name must contain 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        [StringLength(20, ErrorMessage = "Surname cannot exceed 20 characters")]
        [MinLength(3, ErrorMessage = "Surname must contain 3 characters")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Username is required")]
        [StringLength(20, ErrorMessage = "Username cannot exceed 20 characters")]
        [MinLength(3, ErrorMessage = "Username must contain 3 characters")]
        public string Username { get; set; }
        [EmailAddress(ErrorMessage = "Email is valid")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}