namespace Ogranic.Entities
{
    public class ProductDetail
    {
        public int ProductDetailId { get; set; }
        public string Title { get; set; }                // "İçindekiler", "Uyarı"...
        public string Description { get; set; }
        public string ProductDetailImageUrl { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

    }
}
