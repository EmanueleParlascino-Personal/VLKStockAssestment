using Microsoft.AspNetCore.Mvc;
using VLKStockAssessment.Client.Models;

[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly AccountService _account;
    public StockController(AccountService account) => _account = account;

    [HttpGet("summary")]
    public IActionResult GetSummary()
    {
        return Ok(new AccountSummary
        {
            CashBalance = _account.CashBalance,
            AppleSharesOwned = _account.AppleShares
        });
    }

    [HttpPost("buy")]
    public IActionResult Buy([FromBody] int shares)
    {
        const decimal applePrice = 200.00m;

        if (_account.TryPurchase(shares, applePrice))
        {
            return Ok(new AccountSummary
            {
                CashBalance = _account.CashBalance,
                AppleSharesOwned = _account.AppleShares
            });
        }
        return BadRequest("Insufficient funds to complete the purchase.");
    }
}