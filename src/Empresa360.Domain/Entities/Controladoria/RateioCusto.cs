using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Controladoria;

public class RateioCusto : BaseEmpresaEntity
{
    public Guid CentroCustoId { get; set; }
    public TipoCusto TipoCusto { get; set; }
    public decimal Valor { get; set; }
    public Guid OrigemId { get; set; }
    public string OrigemTipo { get; set; } = string.Empty;
    public string Periodo { get; set; } = string.Empty;
}
