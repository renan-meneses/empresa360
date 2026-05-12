using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Cadastro;

public class Usuario : BaseEmpresaEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public Guid PerfilId { get; set; }
    public string? Telefone { get; set; }
    public bool AlterarSenhaProximoLogin { get; set; }
}
