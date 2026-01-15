namespace Factory.Payment.Implementations;

internal class BankTransferForPamentProvider : IPaymentProvider
{
  public PaymentResult Pay(decimal amount, Currency currency)
  {
    if (amount <= 0)
      return new PaymentResult { Message = "The bank transfer amount haven't been 0 or negativ"};
    if (currency == Currency.NULL)
      return new PaymentResult { Message = "The bank transfer currency haven't been null."};

    return new PaymentResult { Message = $"The bank transfer amount is {amount}, and the currency is {currency}.", Success = true };
  }
}
