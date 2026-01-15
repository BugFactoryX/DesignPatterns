using Factory.Payment.Implementations;

namespace Factory.Payment.Creators;

internal class PaypalPaymentCreator : PaymentCreator
{
  protected override IPaymentProvider Payment()
  {
    return new PaypalPaymentProvider();
  }
}
