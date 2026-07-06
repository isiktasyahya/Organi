namespace Ogranic.Entities
{
    public class Cart
    {
        public int CartId { get; set; }
        public string? UserId { get; set; }              // giriş yapan kullanıcı (null = misafir)
        public string? SessionId { get; set; }           // misafir sepeti için
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
