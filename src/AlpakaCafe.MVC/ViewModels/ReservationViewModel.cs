namespace AlpakaCafe.MVC.ViewModels
{
    public class ReservationViewModel
    {
        public int ReservationId { get; set; }
        public int NumberOfPeople { get; set; }
        public string Status { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
