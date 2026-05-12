using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Cadastro;

public class Perfil : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool IsAdmin { get; set; }
}
