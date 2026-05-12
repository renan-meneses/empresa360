using Empresa360.Application.Features.Estoque.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Empresa360.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EstoqueController : ControllerBase
{
    private readonly IMediator _mediator;

    public EstoqueController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("importar-xml")]
    public async Task<IActionResult> ImportarXML([FromBody] ImportarXMLNotaFiscalCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(new { success = result });
    }
}
