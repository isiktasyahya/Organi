namespace Ogranic.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int? DiscountPercentage { get; set; }   // kartlardaki "-27%" rozeti
        public double AverageRating { get; set; }       // ortalama puan
        public int ReviewCount { get; set; }

        public int StockQuantity { get; set; }          // satın alındıkça düşer
        public string Unit { get; set; } = "kg";         // "kg" / "adet"
        public string? BadgeText { get; set; }           // "MEATS" gibi köşe etiketi
        public bool IsActive { get; set; } = true;

        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<ProductDetail> ProductDetails { get; set; } = new List<ProductDetail>();
        // Besin değerleri (100g başına) — karşılaştırma için
        public int? Calories { get; set; }          // Kalori (kcal)
        public double? Protein { get; set; }        // Protein (g)
        public double? Fat { get; set; }            // Yağ (g)
        public double? Carbohydrates { get; set; }  // Karbonhidrat (g)
        public string? Origin { get; set; }         // Menşei (örn. "Antalya")
    }
}
