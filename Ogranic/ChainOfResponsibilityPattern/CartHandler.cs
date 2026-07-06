namespace Ogranic.ChainOfResponsibilityPattern
{
    public abstract class CartHandler
    {
        private CartHandler _nextHandler;

        public CartHandler SetNext(CartHandler next)
        {
            _nextHandler = next;
            return next;
        }

        public abstract CartValidationResult Handle(CartRequest request);

        protected CartValidationResult Next(CartRequest request)
        {
            if (_nextHandler != null)
                return _nextHandler.Handle(request);

            return new CartValidationResult { IsValid = true };
        }
    }
}