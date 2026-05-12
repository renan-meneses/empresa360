using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Interfaces;

public interface IAuditoriaService
{
    Task RegistrarAsync(
        Guid empresaId,
        Guid usuarioId,
        string modulo,
        string entidade,
        string entidadeId,
        AcaoAuditoria acao,
        string? valorAnterior = null,
        string? valorNovo = null,
        string? ip = null,
        string? motivo = null,
        CancellationToken cancellationToken = default);
}
