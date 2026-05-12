using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Comercial;

public class PedidoVenda : BaseEmpresaEntity
{
    public Guid ClienteId { get; set; }
    public Guid VendedorId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;
    public string? CondicaoPagamento { get; set; }
    public int QuantidadeParcelas { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorDesconto { get; set; }
    public decimal PercentualDesconto { get; set; }
    public decimal ValorFrete { get; set; }
    public StatusPedidoVenda Status { get; set; } = StatusPedidoVenda.Pendente;
    public string? MotivoCancelamento { get; set; }
    public Guid? AprovadorId { get; set; }
    public DateTime? DataAprovacao { get; set; }
    public string? Observacao { get; set; }
    public ICollection<ItemPedidoVenda> Itens { get; set; } = new List<ItemPedidoVenda>();
}
