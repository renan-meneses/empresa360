using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Common;

public class Auditoria : BaseEmpresaEntity
{
    public Guid UsuarioId { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public string Entidade { get; set; } = string.Empty;
    public string EntidadeId { get; set; } = string.Empty;
    public AcaoAuditoria Acao { get; set; }
    public string? ValorAnterior { get; set; }
    public string? ValorNovo { get; set; }
    public string? IP { get; set; }
    public string? Motivo { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
}
