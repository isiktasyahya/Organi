namespace Ogranic.DataAccess.ObserverDessignPattern
{
    public class Discount
    {
        public int DiscountId { get; set; }
        public string DiscountCode { get; set; } // İndirim Kodu
        public int DiscountAmount { get; set; }  // İndirim Tutarı
        public bool DiscountCodeStatus { get; set; }
    }
}
