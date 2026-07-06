namespace Ogranic.Entities
{
    public class Testimonial
    {
        public int TestimonialId { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }          // "Sipariş verme süreci çok pratik..."
        public string NameSurname { get; set; }          // "Ahmet Çelik"
        public string Title { get; set; }                // "Düzenli Müşteri"
        public bool IsActive { get; set; } = true;
    }
}
