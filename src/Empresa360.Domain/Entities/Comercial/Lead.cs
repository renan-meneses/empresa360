using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Comercial;

public class Lead : BaseEmpresaEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Empresa { get; set; }
    public string? Origem { get; set; }
    public EtapaFunil EtapaFunil { get; set; } = EtapaFunil.Prospect;
    public Guid VendedorId { get; set; }
    public decimal? ValorEstimado { get; set; }
    public string? Observacao { get; set; }
    public DateTime? DataConversao { get; set; }
    public Guid? ClienteId { get; set; }
}
