using System.ComponentModel.DataAnnotations;

namespace MyTaskApp.Models.ViewModel
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage =("Valid email daalo!"))]    
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password required hai")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
