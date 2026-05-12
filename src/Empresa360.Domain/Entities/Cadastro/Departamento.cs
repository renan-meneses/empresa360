using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Cadastro;

public class Departamento : BaseEmpresaEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public Guid? CentroCustoId { get; set; }
}
