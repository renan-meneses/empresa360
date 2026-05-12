using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Cadastro;

public class CategoriaProduto : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public Guid? CategoriaPaiId { get; set; }
}
