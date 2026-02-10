public class AccountService
{
    public decimal CashBalance { get; private set; } = 10000.00m;
    public int AppleShares { get; private set; } = 0;

    public bool TryPurchase(int shares, decimal price)
    {
        if (shares <= 0) return false;

        decimal total = shares * price;
        if (total <= CashBalance)
        {
            CashBalance -= total;
            AppleShares += shares;
            return true;
        }
        return false;
    }
}