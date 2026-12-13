using System;
using System.Threading;
using System.Threading.Tasks;
using ATM.Application.DTOs;
using ATM.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountsController(AccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var accounts = await _accountService.GetAllAccountsAsync(cancellationToken);
        return Ok(accounts);
    }

    [HttpGet("{id:guid}/transactions")]
    public async Task<IActionResult> GetTransactions(Guid id, CancellationToken cancellationToken)
    {
        var transactions = await _accountService.GetTransactionsAsync(id, cancellationToken);
        return Ok(transactions);
    }

    [HttpPost("{id:guid}/deposit")]
    public async Task<IActionResult> Deposit(Guid id, [FromBody] DepositRequest request, CancellationToken cancellationToken)
    {
        await _accountService.DepositAsync(id, request.Amount, cancellationToken);
        return NoContent(); // 204
    }

    [HttpPost("{id:guid}/withdraw")]
    public async Task<IActionResult> Withdraw(Guid id, [FromBody] WithdrawRequest request, CancellationToken cancellationToken)
    {
        await _accountService.WithdrawAsync(id, request.Amount, cancellationToken);
        return NoContent(); // 204
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request, CancellationToken cancellationToken)
    {
        await _accountService.TransferAsync(request.FromAccountId, request.ToAccountId, request.Amount, cancellationToken);
        return NoContent(); // 204
    }
}