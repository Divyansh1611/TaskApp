using System.ComponentModel.DataAnnotations;

namespace MyTaskApp.Models.ViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Naam required hai")]
        public string FullName { get; set; } = string.Empty;


        [Required(ErrorMessage ="Email required hai ")]
        [EmailAddress(ErrorMessage ="valid email daalo")]
        public string Email { get; set; } = string.Empty ;


        [Required(ErrorMessage = "Password require hai ")]
        [MinLength(6, ErrorMessage = "Minimum 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;


        [Required(ErrorMessage ="Confirm password required hai")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage ="Dono Password match nahi kar rhe hai ")]
        public string ConfirmPassword { get; set;} = string.Empty;

    }
}
