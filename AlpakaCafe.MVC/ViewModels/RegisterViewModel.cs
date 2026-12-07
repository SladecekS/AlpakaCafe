
using System.ComponentModel.DataAnnotations;

namespace AlpakaCafe.MVC.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ime je obavezno.")]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Prezime je obavezno.")]
        [StringLength(100)]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Email je obavezan.")]
        [EmailAddress(ErrorMessage = "Unesite ispravnu email adresu.")]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        [StringLength(255, MinimumLength = 6,
            ErrorMessage = "Lozinka mora imati najmanje 6 karaktera.")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Potvrdite lozinku.")]
        [Compare("Password", ErrorMessage = "Lozinke se ne poklapaju.")]
        public string ConfirmPassword { get; set; } = "";

        [StringLength(12)]
        public string? PhoneNumber { get; set; }
    }
}
