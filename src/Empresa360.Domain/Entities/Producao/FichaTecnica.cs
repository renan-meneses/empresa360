using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Producao;

public class FichaTecnica : BaseEmpresaEntity
{
    public Guid ProdutoId { get; set; }
    public string Versao { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;
    public decimal TempoProducaoEstimado { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public ICollection<ItemFichaTecnica> Itens { get; set; } = new List<ItemFichaTecnica>();
}
