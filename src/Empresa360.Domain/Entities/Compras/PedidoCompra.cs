using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Compras;

public class PedidoCompra : BaseEmpresaEntity
{
    public Guid FornecedorId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;
    public DateTime? DataPrevistaEntrega { get; set; }
    public string? CondicaoPagamento { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorFrete { get; set; }
    public decimal ValorDesconto { get; set; }
    public StatusPedidoCompra Status { get; set; } = StatusPedidoCompra.Pendente;
    public Guid? AprovadorId { get; set; }
    public DateTime? DataAprovacao { get; set; }
    public string? Observacao { get; set; }
    public ICollection<ItemPedidoCompra> Itens { get; set; } = new List<ItemPedidoCompra>();
}
