using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Financeiro;

public class ContaPagar : BaseEmpresaEntity
{
    public Guid? FornecedorId { get; set; }
    public Guid? PedidoCompraId { get; set; }
    public Guid? NotaFiscalId { get; set; }
    public Guid? CentroCustoId { get; set; }
    public string NumeroTitulo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal ValorPago { get; set; }
    public decimal Saldo => Valor - ValorPago;
    public DateTime DataVencimento { get; set; }
    public DateTime? DataPagamento { get; set; }
    public StatusTitulo Status { get; set; } = StatusTitulo.Aberto;
    public string? Observacao { get; set; }
}
