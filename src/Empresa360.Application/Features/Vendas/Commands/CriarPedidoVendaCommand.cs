using Empresa360.Application.Common.Interfaces;
using Empresa360.Domain.Entities.Comercial;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Empresa360.Application.Features.Vendas.Commands;

public class CriarPedidoVendaCommand : IRequest<Guid>
{
    public Guid EmpresaId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid VendedorId { get; set; }
    public string? CondicaoPagamento { get; set; }
    public int QuantidadeParcelas { get; set; }
    public decimal ValorFrete { get; set; }
    public string? Observacao { get; set; }
    public List<ItemPedidoVendaDto> Itens { get; set; } = new();
}

public class ItemPedidoVendaDto
{
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal PercentualDesconto { get; set; }
}

public class CriarPedidoVendaCommandHandler : IRequestHandler<CriarPedidoVendaCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CriarPedidoVendaCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CriarPedidoVendaCommand request, CancellationToken cancellationToken)
    {
        var pedido = new PedidoVenda
        {
            EmpresaId = request.EmpresaId,
            ClienteId = request.ClienteId,
            VendedorId = request.VendedorId,
            Numero = await GerarNumeroAsync(cancellationToken),
            CondicaoPagamento = request.CondicaoPagamento,
            QuantidadeParcelas = request.QuantidadeParcelas,
            ValorFrete = request.ValorFrete,
            Observacao = request.Observacao,
            Status = Domain.Enums.StatusPedidoVenda.Pendente
        };

        decimal total = 0;
        foreach (var item in request.Itens)
        {
            var valorDesconto = item.Quantidade * item.PrecoUnitario * item.PercentualDesconto / 100m;
            var valorTotal = item.Quantidade * item.PrecoUnitario - valorDesconto;
            total += valorTotal;

            pedido.Itens.Add(new ItemPedidoVenda
            {
                PedidoVendaId = pedido.Id,
                ProdutoId = item.ProdutoId,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario,
                PercentualDesconto = item.PercentualDesconto,
                ValorDesconto = valorDesconto,
                ValorTotal = valorTotal
            });
        }

        pedido.ValorTotal = total + request.ValorFrete;

        _context.PedidosVenda.Add(pedido);
        await _context.SaveChangesAsync(cancellationToken);

        return pedido.Id;
    }

    private async Task<string> GerarNumeroAsync(CancellationToken cancellationToken)
    {
        var count = await _context.PedidosVenda.CountAsync(cancellationToken);
        return $"PV-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D5}";
    }
}
