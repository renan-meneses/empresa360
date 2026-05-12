using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Financeiro;

public class ContaReceber : BaseEmpresaEntity
{
    public Guid ClienteId { get; set; }
    public Guid? PedidoVendaId { get; set; }
    public Guid? NotaFiscalId { get; set; }
    public string NumeroTitulo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal ValorRecebido { get; set; }
    public decimal Saldo => Valor - ValorRecebido;
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public StatusTitulo Status { get; set; } = StatusTitulo.Aberto;
    public int Parcela { get; set; }
    public Guid? BoletoId { get; set; }
    public Guid? CentroCustoId { get; set; }
    public string? Observacao { get; set; }
}
