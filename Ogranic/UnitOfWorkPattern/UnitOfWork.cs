using Ogranic.Context;

namespace Ogranic.UnitOfWorkPattern
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OgranicContext _context;

        public UnitOfWork(OgranicContext context)
        {
            _context = context;
        }

        public void Commit()
        {
            _context.SaveChanges();   // tek noktadan kaydet
        }
    }
}