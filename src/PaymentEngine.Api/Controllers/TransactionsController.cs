using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentEngine.Application.Transactions.Commands;

namespace PaymentEngine.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(IMediator mediator, ILogger<TransactionsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Realiza um crédito na conta
    /// </summary>
    [HttpPost("credit")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Guid>> Credit([FromBody] CreditCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.ErrorMessage);

        return Ok(result.Value);
    }

    /// <summary>
    /// Realiza um débito na conta
    /// </summary>
    [HttpPost("debit")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Guid>> Debit([FromBody] DebitCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.ErrorMessage);

        return Ok(result.Value);
    }

    /// <summary>
    /// Reserva um valor na conta
    /// </summary>
    [HttpPost("reserve")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Guid>> Reserve([FromBody] ReserveCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.ErrorMessage);

        return Ok(result.Value);
    }

    /// <summary>
    /// Captura um valor previamente reservado
    /// </summary>
    [HttpPost("capture")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Guid>> Capture([FromBody] CaptureCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.ErrorMessage);

        return Ok(result.Value);
    }

    /// <summary>
    /// Reverte uma transação anterior
    /// </summary>
    [HttpPost("reversal")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Guid>> Reversal([FromBody] ReversalCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.ErrorMessage);

        return Ok(result.Value);
    }

    /// <summary>
    /// Transfere um valor entre contas
    /// </summary>
    [HttpPost("transfer")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Guid>> Transfer([FromBody] TransferCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(result.ErrorMessage);

        return Ok(result.Value);
    }
}

