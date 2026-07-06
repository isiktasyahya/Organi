namespace Ogranic.ChainOfResponsibilityPattern
{
    public class ProductActiveHandler : CartHandler
    {
        public override CartValidationResult Handle(CartRequest request)
        {
            if (!request.Product.IsActive)
            {
                return new CartValidationResult
                {
                    IsValid = false,
                    Message = "Bu ürün şu anda satışta değil."
                };
            }

            // Geçtiyse sonraki halkaya devret
            return Next(request);
        }
    }
}