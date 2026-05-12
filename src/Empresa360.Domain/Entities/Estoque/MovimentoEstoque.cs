using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Estoque;

public class MovimentoEstoque : BaseEmpresaEntity
{
    public Guid ProdutoId { get; set; }
    public Guid DepositoId { get; set; }
    public Guid? LoteId { get; set; }
    public TipoMovimentoEstoque TipoMovimento { get; set; }
    public decimal Quantidade { get; set; }
    public decimal CustoUnitario { get; set; }
    public string? DocumentoOrigem { get; set; }
    public Guid? DocumentoOrigemId { get; set; }
    public Guid UsuarioId { get; set; }
    public DateTime DataMovimento { get; set; } = DateTime.UtcNow;
    public string? Observacao { get; set; }
}
