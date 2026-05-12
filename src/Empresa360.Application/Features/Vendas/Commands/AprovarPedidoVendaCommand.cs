using Empresa360.Application.Common.Interfaces;
using Empresa360.Domain.Enums;
using Empresa360.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Empresa360.Application.Features.Vendas.Commands;

public class AprovarPedidoVendaCommand : IRequest<bool>
{
    public Guid PedidoId { get; set; }
    public Guid AprovadorId { get; set; }
}

public class AprovarPedidoVendaCommandHandler : IRequestHandler<AprovarPedidoVendaCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IAuditoriaService _auditoria;

    public AprovarPedidoVendaCommandHandler(IApplicationDbContext context, IAuditoriaService auditoria)
    {
        _context = context;
        _auditoria = auditoria;
    }

    public async Task<bool> Handle(AprovarPedidoVendaCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _context.PedidosVenda
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == request.PedidoId, cancellationToken);

        if (pedido is null)
            throw new InvalidOperationException("Pedido não encontrado.");

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Id == pedido.ClienteId, cancellationToken);

        if (cliente is null || cliente.Status != StatusCliente.Ativo)
            throw new InvalidOperationException("Cliente inativo ou não encontrado.");

        if (cliente.CreditoUtilizado + pedido.ValorTotal > cliente.LimiteCredito)
            throw new InvalidOperationException("Limite de crédito insuficiente.");

        pedido.Status = StatusPedidoVenda.Aprovado;
        pedido.AprovadorId = request.AprovadorId;
        pedido.DataAprovacao = DateTime.UtcNow;

        _context.PedidosVenda.Update(pedido);
        await _context.SaveChangesAsync(cancellationToken);

        await _auditoria.RegistrarAsync(
            pedido.EmpresaId, request.AprovadorId, "Vendas",
            "PedidoVenda", pedido.Id.ToString(),
            AcaoAuditoria.Aprovar, null, null, null,
            "Pedido aprovado", cancellationToken);

        return true;
    }
}
