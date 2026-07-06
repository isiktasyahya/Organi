namespace Ogranic.Entities
{
    public class NewsletterSubscriber
    {
        public int NewsletterSubscriberId { get; set; }
        public string ContactInfo { get; set; }           // e-posta veya telefon
        public DateTime SubscribedAt { get; set; } = DateTime.Now;
    }
}
