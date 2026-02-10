public class OrderRequest
{
    public int Quantity { get; set; }
    public decimal PriceAtTimeOfOrder { get; set; } = 200.00m; 
}

public class AccountState
{
    public decimal CashBalance { get; set; }
    public int AppleShares { get; set; }
}