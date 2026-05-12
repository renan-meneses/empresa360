using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Financeiro;

public class Boleto : BaseEntity
{
    public Guid ContaReceberId { get; set; }
    public string CodigoBarras { get; set; } = string.Empty;
    public string LinhaDigitavel { get; set; } = string.Empty;
    public string NossoNumero { get; set; } = string.Empty;
    public bool RemessaEnviada { get; set; }
    public DateTime? DataEnvioRemessa { get; set; }
    public string? ArquivoRemessa { get; set; }
    public string? ArquivoRetorno { get; set; }
}
