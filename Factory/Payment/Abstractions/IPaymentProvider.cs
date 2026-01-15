namespace Factory.Payment.Abstractions;

internal interface IPaymentProvider
{
  PaymentResult Pay(decimal amount, Currency currency);
}
