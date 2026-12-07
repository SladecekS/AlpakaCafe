using System.ComponentModel.DataAnnotations;

namespace AlpakaCafe.MVC.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Unesite email.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Unesite lozinku.")]
        public string Password { get; set; }
    }
}
