using NasaPhoto.Domain;

namespace NasaPhoto.Web.ViewModels
{
    public class ApodSearchViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<Apod> Results { get; set; } = new();

        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 6;

        public int TotalPages =>
            Results == null || !Results.Any()
                ? 1
                : (int)Math.Ceiling(Results.Count / (double)PageSize);

        public List<Apod> PagedResults =>
            Results?
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList()
            ?? new List<Apod>();

        public bool HasSearched { get; set; }
    }
}
