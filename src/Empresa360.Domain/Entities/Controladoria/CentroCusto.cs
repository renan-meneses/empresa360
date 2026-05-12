using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Controladoria;

public class CentroCusto : BaseEmpresaEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public Guid? CentroCustoPaiId { get; set; }
    public TipoCentroCusto Tipo { get; set; }
    public bool Ativo { get; set; } = true;
}
