namespace Ogranic.ChainOfResponsibilityPattern
{
    public class QuantityHandler : CartHandler
    {
        public override CartValidationResult Handle(CartRequest request)
        {
            if (request.Quantity <= 0)
            {
                return new CartValidationResult
                {
                    IsValid = false,
                    Message = "Geçersiz miktar. En az 1 adet eklemelisiniz."
                };
            }

            return Next(request);
        }
    }
}