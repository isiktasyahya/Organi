using Ogranic.Context;
using Ogranic.CQRSPattern.Results;

namespace Ogranic.CQRSPattern.Handlers
{
    public class GetProductQueryHandler
    {
        private readonly OgranicContext _context;

        public GetProductQueryHandler(OgranicContext context)
        {
            _context = context;
        }

        public List<GetProductQueryResult> Handle(int page, int pageSize)
        {
            var values = _context.Products
                .Where(x => x.IsActive)
                .Skip((page - 1) * pageSize)   // önceki sayfaları atla
                .Take(pageSize)                 // bu sayfanın ürünlerini al
                .Select(p => new GetProductQueryResult
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    OldPrice = p.OldPrice,
                    DiscountPercentage = p.DiscountPercentage,
                    AverageRating = p.AverageRating,
                    BadgeText = p.BadgeText,
                    CategoryId = p.CategoryId
                })
                .ToList();

            return values;
        }

        public int GetTotalCount()
        {
            return _context.Products.Count(x => x.IsActive);
        }
    }
}
