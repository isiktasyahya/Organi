namespace Ogranic.ChainOfResponsibilityPattern
{
    public class StockHandler : CartHandler
    {
        public override CartValidationResult Handle(CartRequest request)
        {
            if (request.Product.StockQuantity < request.Quantity)
            {
                return new CartValidationResult
                {
                    IsValid = false,
                    Message = $"Yetersiz stok. Mevcut: {request.Product.StockQuantity} adet."
                };
            }

            return Next(request);
        }
    }
}