namespace Ogranic.ChainOfResponsibilityPattern
{
    public class CartValidationResult
    {
        public bool IsValid { get; set; } = true;
        public string Message { get; set; } = "";
    }
}
