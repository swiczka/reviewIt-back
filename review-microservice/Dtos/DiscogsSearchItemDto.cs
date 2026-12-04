namespace review_microservice.Dtos
{
    public class DiscogsSearchItemDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public int? Year { get; set; }

        public string? Country { get; set; }

        public IReadOnlyCollection<string> Genre { get; set; } = Array.Empty<string>();

        public string? CoverImage { get; set; }
    }
}