namespace VLKStockAssessment.Client.Models;

public class AccountSummary
{
    public decimal CashBalance { get; set; }
    public int AppleSharesOwned { get; set; }
    public decimal CurrentApplePrice { get; set; } = 200.00m;
}
