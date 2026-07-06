namespace Ogranic.Entities
{
    public class Blog
    {
        public int BlogId { get; set; }
        public string Title { get; set; }                // "Organik Tarımın Toprakla Başlayan Hikayesi"
        public string Subtitle { get; set; }             // "Tarladan Sofraya"
        public string Excerpt { get; set; }              // kartta görünen kısa açıklama
        public string? Content { get; set; }             // detay sayfası için tam metin
        public string ImageUrl { get; set; }
        public string AuthorName { get; set; } = "Admin";
        public int CommentCount { get; set; }
        public DateTime PublishedAt { get; set; } = DateTime.Now;
        public bool IsPublished { get; set; } = true;
    }
}
