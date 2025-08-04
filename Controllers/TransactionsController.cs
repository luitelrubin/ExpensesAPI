using Expenses.API.Models;
using Expenses.API.Data;
using Expenses.API.Data.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace Expenses.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionsController(ITransactionService transactionService) : ControllerBase
{
    [HttpPost("Create")]
    public IActionResult CreateTransaction([FromBody] PostTransactionDto payLoad)
    {
        var tx = transactionService.Create(payLoad);
        return Ok(tx);
    }

    [HttpGet("All")]
    public IActionResult ListTransactions()
    {
        var txList = transactionService.RetrieveAll();
        if (txList == null)
            return NotFound();
        return Ok(txList);
    }

    [HttpGet("Details/{id}")]
    public IActionResult GetTransaction(int id)
    {
        var tx = transactionService.RetrieveById(id);
        if (tx == null)
            return NotFound();
        return Ok(tx);
    }

    [HttpPut("Update/{id}")]
    public IActionResult UpdateTransaction(int id, [FromBody] PutTransactionDto payLoad)
    {
        var tx = transactionService.Update(id, payLoad);
        if (tx == null)
            return NotFound();
        return Ok(tx);
    }

    [HttpDelete("Delete/{id}")]
    public IActionResult DeleteTransaction(int id)
    {
        transactionService.Delete(id);
        return Ok();
    }
}
