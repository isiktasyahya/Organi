namespace Ogranic.Entities
{
    public class Banner
    {
        public int BannerId { get; set; }
        public string Title { get; set; }                // "Organik Sebzeler & Gıdalarla Healthy"
        public string Subtitle { get; set; }             // "%100 Organik Gıda"
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string? ButtonText { get; set; }          // "Abone Ol"
        public string? ButtonUrl { get; set; }
    }
}
