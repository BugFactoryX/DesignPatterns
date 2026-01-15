using Factory.Payment.Implementations;

namespace Factory.Payment.Creators;

internal class CarPaymentCreator : PaymentCreator
{
  protected override IPaymentProvider Payment()
  {
    return new CardPaymentProvider();
  }
}
