using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentEngine.Application.Accounts.Queries;

namespace PaymentEngine.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(IMediator mediator, ILogger<AccountsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Obtém informações de uma conta
    /// </summary>
    /// <param name="accountId">ID da conta</param>
    /// <returns>Informações da conta</returns>
    [HttpGet("{accountId}")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountDto>> GetAccount(Guid accountId)
    {
        var query = new GetAccountQuery { AccountId = accountId };
        var result = await _mediator.Send(query);

        if (result.IsFailure)
            return NotFound(result.ErrorMessage);

        return Ok(result.Value);
    }
}

