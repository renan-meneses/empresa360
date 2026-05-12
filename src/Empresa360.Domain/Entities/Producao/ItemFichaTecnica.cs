using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Producao;

public class ItemFichaTecnica : BaseEntity
{
    public Guid FichaTecnicaId { get; set; }
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public string UnidadeMedida { get; set; } = string.Empty;
    public decimal PercentualPerda { get; set; }
}
