using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Compras;

public class SolicitacaoCompra : BaseEmpresaEntity
{
    public string Numero { get; set; } = string.Empty;
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public DateTime DataSolicitacao { get; set; } = DateTime.UtcNow;
    public string? Justificativa { get; set; }
    public Guid SolicitanteId { get; set; }
    public Guid? AprovadorId { get; set; }
    public bool Aprovada { get; set; }
    public Guid? PedidoCompraId { get; set; }
}
