using Factory.Payment.Creators;

var payByCard = new CarPaymentCreator();
var result = payByCard.Send(10000, Currency.EUR);
Console.WriteLine(
    "Success: " + result.Success + " | Message: " + result.Message
);
Console.ReadKey();