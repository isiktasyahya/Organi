namespace Ogranic.Models
{
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Bu satırın toplamı (fiyat × adet)
        public decimal SubTotal => UnitPrice * Quantity;
    }
}