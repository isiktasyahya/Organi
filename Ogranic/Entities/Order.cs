namespace Ogranic.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }           // "ORG-1042"
        public string UserId { get; set; }                // hangi kullanıcı aldı

        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? CouponCode { get; set; }

        public string Status { get; set; } = "Beklemede"; // Beklemede / Hazırlanıyor / Kargoda / Teslim Edildi / İptal
        public string ShippingAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
