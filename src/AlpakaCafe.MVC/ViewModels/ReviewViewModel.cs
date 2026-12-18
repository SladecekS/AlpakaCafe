namespace AlpakaCafe.MVC.ViewModels
{
    public class ReviewViewModel
    {
        public int ReviewId { get; set; }

        public int ReservationId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public DateTime Created { get; set; }

        public string UserEmail { get; set; }
    }
}
