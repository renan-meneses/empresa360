using Empresa360.Application.Features.Producao.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Empresa360.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ProducaoController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProducaoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("ordens-producao")]
    public async Task<IActionResult> CriarOrdemProducao([FromBody] CriarOrdemProducaoCommand command)
    {
        var opId = await _mediator.Send(command);
        return Created($"/api/v1/producao/ordens-producao/{opId}", new { id = opId });
    }
}
