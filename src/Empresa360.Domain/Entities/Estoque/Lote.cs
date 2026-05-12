using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Estoque;

public class Lote : BaseEmpresaEntity
{
    public string Codigo { get; set; } = string.Empty;
    public Guid ProdutoId { get; set; }
    public DateTime? DataFabricacao { get; set; }
    public DateTime? DataValidade { get; set; }
    public string? NotaFiscalEntrada { get; set; }
}
