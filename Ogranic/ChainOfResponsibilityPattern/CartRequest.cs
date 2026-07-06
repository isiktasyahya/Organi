using Ogranic.Entities;

namespace Ogranic.ChainOfResponsibilityPattern
{
    public class CartRequest
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
    }
}
