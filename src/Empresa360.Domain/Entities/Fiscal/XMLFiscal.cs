using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Fiscal;

public class XMLFiscal : BaseEntity
{
    public Guid NotaFiscalId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public string? CaminhoArquivo { get; set; }
}
