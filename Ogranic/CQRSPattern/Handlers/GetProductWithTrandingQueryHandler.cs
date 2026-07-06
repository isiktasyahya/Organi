using Ogranic.Context;
using Ogranic.CQRSPattern.Results;

namespace Ogranic.CQRSPattern.Handlers
{
    public class GetProductWithTrandingQueryHandler
    {
        private readonly OgranicContext _context;

        public GetProductWithTrandingQueryHandler(OgranicContext context)
        {
            _context = context;
        }
        public List<GetProductWithTrandingQueryResult> Handle()
        {
            var values = _context.Products.
                Where(x => x.IsActive).
                OrderByDescending(z=>z.AverageRating).
                Take(5).
                Select(y => new GetProductWithTrandingQueryResult
                {
                    ProductId = y.ProductId,
                    ImageUrl = y.ImageUrl,
                    Name = y.Name,
                    OldPrice = y.OldPrice,
                    AverageRating = y.AverageRating,
                    Price = y.Price
                }).ToList();
            return values;
        }




    }
}
