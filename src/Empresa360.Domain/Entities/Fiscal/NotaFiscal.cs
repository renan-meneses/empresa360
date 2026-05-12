using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Fiscal;

public class NotaFiscal : BaseEmpresaEntity
{
    public TipoNotaFiscal Tipo { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string ChaveAcesso { get; set; } = string.Empty;
    public Guid? EmitenteId { get; set; }
    public Guid? DestinatarioId { get; set; }
    public DateTime DataEmissao { get; set; }
    public DateTime? DataAutorizacao { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorBaseCalculo { get; set; }
    public decimal ValorICMS { get; set; }
    public decimal ValorIPI { get; set; }
    public StatusNotaFiscal Status { get; set; } = StatusNotaFiscal.Pendente;
    public string? Protocolo { get; set; }
    public Guid? PedidoCompraId { get; set; }
    public Guid? PedidoVendaId { get; set; }
    public string? MotivoCancelamento { get; set; }
}
