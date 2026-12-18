using System.ComponentModel.DataAnnotations;

namespace AlpakaCafe.MVC.ViewModels
{
    public class CreateReviewViewModel
    {
        public int ReservationId { get; set; }

        [Range(1, 5, ErrorMessage = "Ocena mora biti između 1 i 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Unesite komentar.")]
        public string Comment { get; set; } = string.Empty;
    }
}
