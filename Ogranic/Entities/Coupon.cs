namespace Ogranic.Entities
{
    public class Coupon
    {
        public int CouponId { get; set; }
        public string Code { get; set; }                  // "INDIRIM10"
        public int DiscountPercentage { get; set; }
        public decimal? MinOrderAmount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
