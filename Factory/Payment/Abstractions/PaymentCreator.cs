namespace Factory.Payment.Abstractions;

internal abstract class PaymentCreator
{
  public PaymentResult Send(decimal amount, Currency currency)
  {
    var payment = Payment();
    return payment.Pay(amount, currency);
  }
  protected abstract IPaymentProvider Payment();
}
