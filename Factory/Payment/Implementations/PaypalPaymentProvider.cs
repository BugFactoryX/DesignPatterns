namespace Factory.Payment.Implementations;

internal class PaypalPaymentProvider : IPaymentProvider
{
  public PaymentResult Pay(decimal amount, Currency currency)
  {
    if (amount <= 0)
      return new PaymentResult { Message = "The payment amount haven't been 0 or negativ", Success = false };
    if (currency == Currency.NULL)
      return new PaymentResult { Message = "The payment currency haven't been null.", Success = false };

    return new PaymentResult { Message = $"Payment amount is {amount}, and the currency is {currency}.", Success = true };
  }
}
