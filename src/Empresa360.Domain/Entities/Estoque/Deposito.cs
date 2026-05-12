using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Estoque;

public class Deposito : BaseEmpresaEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativo { get; set; } = true;
}
