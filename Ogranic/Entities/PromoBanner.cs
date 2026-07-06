namespace Ogranic.Entities
{
    public class PromoBanner
    {
        public int PromoBannerId { get; set; }
        public string SubTitle { get; set; }             // "Doğanın Tadı" / "Doğal Yaşa, Sağlıklı Kal"
        public string Title { get; set; }                // "Tüm Meyve Ürünlerinde"
        public string Description { get; set; }
        public int DiscountPercentage { get; set; }      // 68
        public string ImageUrl { get; set; }
        public string ButtonText { get; set; } = "Hemen Keşfet";
        public string? ButtonUrl { get; set; }
        public DateTime? EndDate { get; set; }            // DOLU → sayaç göster | BOŞ → gösterme
        public int DisplayOrder { get; set; }             // 1 = üstteki, 2 = alttaki
        public bool IsActive { get; set; } = true;
    }
}
