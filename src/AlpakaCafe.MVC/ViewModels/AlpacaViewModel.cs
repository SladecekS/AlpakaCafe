namespace AlpakaCafe.MVC.ViewModels
{
    public class AlpacaViewModel
    {
        public int AlpacaId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime BirthDate { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
