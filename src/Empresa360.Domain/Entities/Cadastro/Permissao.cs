using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Cadastro;

public class Permissao : BaseEntity
{
    public Guid PerfilId { get; set; }
    public string Modulo { get; set; } = string.Empty;
    public string Recurso { get; set; } = string.Empty;
    public bool Ler { get; set; }
    public bool Escrever { get; set; }
    public bool Excluir { get; set; }
    public bool Aprovar { get; set; }
}
