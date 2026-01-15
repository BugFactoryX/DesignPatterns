namespace Factory.Payment.Creators;

internal class BankTransferPaymentCreator : PaymentCreator
{
  protected override IPaymentProvider Payment()
  {
    return new BankTransferForPamentProvider();
  }
}
