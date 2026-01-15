namespace Factory.Payment.Abstractions;

record PaymentResult
{
  public Guid TransactionId { get; set; }
  public bool Success { get; set; }
  public string Message { get; set; } = string.Empty;
}
