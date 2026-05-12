using Empresa360.Application.Common.Interfaces;
using Empresa360.Domain.Entities.Producao;
using Empresa360.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Empresa360.Application.Features.Producao.Commands;

public class CriarOrdemProducaoCommand : IRequest<Guid>
{
    public Guid EmpresaId { get; set; }
    public Guid ProdutoId { get; set; }
    public Guid FichaTecnicaId { get; set; }
    public Guid? PedidoVendaId { get; set; }
    public decimal Quantidade { get; set; }
    public DateTime? DataPrevistaConclusao { get; set; }
}

public class CriarOrdemProducaoCommandHandler : IRequestHandler<CriarOrdemProducaoCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CriarOrdemProducaoCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CriarOrdemProducaoCommand request, CancellationToken cancellationToken)
    {
        var ficha = await _context.FichasTecnicas
            .Include(f => f.Itens)
            .FirstOrDefaultAsync(f => f.Id == request.FichaTecnicaId, cancellationToken);

        if (ficha is null)
            throw new InvalidOperationException("Ficha técnica não encontrada.");

        var op = new OrdemProducao
        {
            EmpresaId = request.EmpresaId,
            Numero = await GerarNumeroAsync(cancellationToken),
            ProdutoId = request.ProdutoId,
            FichaTecnicaId = request.FichaTecnicaId,
            PedidoVendaId = request.PedidoVendaId,
            QuantidadePrevista = request.Quantidade,
            DataPrevistaConclusao = request.DataPrevistaConclusao,
            Status = StatusOrdemProducao.Planejada,
            CustoMPPrevisto = ficha.Itens.Sum(i => i.Quantidade * request.Quantidade * BuscarCustoInsumo(i.ProdutoId))
        };

        foreach (var item in ficha.Itens)
        {
            op.Insumos.Add(new ItemOrdemProducao
            {
                OrdemProducaoId = op.Id,
                ProdutoId = item.ProdutoId,
                QuantidadePrevista = item.Quantidade * request.Quantidade,
                CustoUnitario = BuscarCustoInsumo(item.ProdutoId)
            });
        }

        _context.OrdensProducao.Add(op);
        await _context.SaveChangesAsync(cancellationToken);

        return op.Id;
    }

    private decimal BuscarCustoInsumo(Guid produtoId) => 0;
    private async Task<string> GerarNumeroAsync(CancellationToken cancellationToken)
    {
        var count = await _context.OrdensProducao.CountAsync(cancellationToken);
        return $"OP-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D5}";
    }
}
