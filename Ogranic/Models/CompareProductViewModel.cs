namespace Ogranic.Models
{
    public class CompareProductViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public double AverageRating { get; set; }
        public int StockQuantity { get; set; }
        public string Unit { get; set; }
        public string CategoryName { get; set; }
        public int? Calories { get; set; }
        public double? Protein { get; set; }
        public double? Fat { get; set; }
        public double? Carbohydrates { get; set; }
        public string? Origin { get; set; }
    }
}