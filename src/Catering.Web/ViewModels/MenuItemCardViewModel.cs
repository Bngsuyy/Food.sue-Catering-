namespace Catering.Web.ViewModels
{
    public class MenuItemCardViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public string Description { get; set; } = "";

        public string ImagePath { get; set; } = "";

        public string Category { get; set; } = "";

        public string CatererName { get; set; } = "";

        public double AverageMenuRating { get; set; }

        public double AverageCatererRating { get; set; }

        public int RatingCount { get; set; }

        public double? DistanceKm { get; set; }

        public bool IsFavorite { get; set; }
    }
}