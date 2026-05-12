using Empresa360.Application.Features.Vendas.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Empresa360.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class VendasController : ControllerBase
{
    private readonly IMediator _mediator;

    public VendasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoVendaCommand command)
    {
        var pedidoId = await _mediator.Send(command);
        return Created($"/api/v1/vendas/{pedidoId}", new { id = pedidoId });
    }

    [HttpPost("{id:guid}/aprovar")]
    public async Task<IActionResult> AprovarPedido(Guid id, [FromBody] AprovarPedidoVendaCommand command)
    {
        if (id != command.PedidoId)
            return BadRequest("Id da rota não corresponde ao Id do comando.");

        var result = await _mediator.Send(command);
        return Ok(new { success = result });
    }
}
