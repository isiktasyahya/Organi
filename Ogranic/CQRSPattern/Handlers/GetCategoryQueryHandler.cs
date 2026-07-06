using Ogranic.Context;
using Ogranic.CQRSPattern.Results;

namespace Ogranic.CQRSPattern.Handlers
{
    public class GetCategoryQueryHandler
    {
        private readonly OgranicContext _context;

        public GetCategoryQueryHandler(OgranicContext context)
        {
            _context = context;
        }
        public List<GetCategoryQueryResult> Handle()
        {
            var values = _context.Categories.Select(x => new GetCategoryQueryResult
            {
                CategoryId = x.CategoryId,
                Name = x.Name
            }).ToList();
            return values;
        }
    }
}
