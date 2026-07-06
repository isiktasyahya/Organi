namespace Ogranic.CQRSPattern.Results
{
    public class GetProductWithTrandingQueryResult
    {
        public int ProductId { get; set; }
        public string Name { get; set; }

        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }

        public double AverageRating { get; set; }
        public string ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
