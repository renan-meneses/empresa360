using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Producao;

public class ItemOrdemProducao : BaseEntity
{
    public Guid OrdemProducaoId { get; set; }
    public Guid ProdutoId { get; set; }
    public decimal QuantidadePrevista { get; set; }
    public decimal QuantidadeReal { get; set; }
    public decimal CustoUnitario { get; set; }
    public decimal CustoTotal => QuantidadeReal * CustoUnitario;
}
