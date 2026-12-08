using System.ComponentModel.DataAnnotations;

namespace AlpakaCafe.MVC.ViewModels
{
    public class TimeSlotGenerationViewModel
    {
        [Required(ErrorMessage = "Izaberite datum.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Unesite početak radnog vremena.")]
        public TimeSpan StartTime { get; set; } = new TimeSpan(10, 0, 0);

        [Required(ErrorMessage = "Unesite kraj radnog vremena.")]
        public TimeSpan EndTime { get; set; } = new TimeSpan(17, 0, 0);

        [Range(1, 1440, ErrorMessage = "Neispravno trajanje termina.")]
        public int DurationMinutes { get; set; } = 90;

        [Range(1, 1000, ErrorMessage = "Kapacitet mora biti veći od nule.")]
        public int Capacity { get; set; } = 20;
    }
}
