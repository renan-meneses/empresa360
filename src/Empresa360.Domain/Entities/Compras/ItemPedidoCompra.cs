using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Compras;

public class ItemPedidoCompra : BaseEntity
{
    public Guid PedidoCompraId { get; set; }
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal ValorTotal => Quantidade * PrecoUnitario;
    public decimal QuantidadeRecebida { get; set; }
}
