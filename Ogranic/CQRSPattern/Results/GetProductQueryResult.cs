namespace Ogranic.CQRSPattern.Results
{
    public class GetProductQueryResult
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int? DiscountPercentage { get; set; }
        public double AverageRating { get; set; }
        public string? BadgeText { get; set; }
        public int CategoryId { get; set; }
    }
}
