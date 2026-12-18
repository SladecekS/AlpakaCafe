namespace AlpakaCafe.MVC.ViewModels
{
    public class TimeSlotViewModel
    {
        public int TimeSlotId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int AvailablePlaces { get; set; }
    }
}
