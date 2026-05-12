using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Comercial;

public class PropostaComercial : BaseEmpresaEntity
{
    public Guid? LeadId { get; set; }
    public Guid? ClienteId { get; set; }
    public Guid VendedorId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;
    public DateTime DataValidade { get; set; }
    public StatusProposta Status { get; set; } = StatusProposta.Rascunho;
    public decimal ValorTotal { get; set; }
    public string? CondicaoPagamento { get; set; }
    public string? Observacao { get; set; }
}
