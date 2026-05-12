using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Compras;

public class Cotacao : BaseEmpresaEntity
{
    public Guid SolicitacaoCompraId { get; set; }
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public DateTime DataCotacao { get; set; } = DateTime.UtcNow;
    public DateTime DataValidade { get; set; }
    public bool Fechada { get; set; }
    public ICollection<CotacaoFornecedor> Fornecedores { get; set; } = new List<CotacaoFornecedor>();
}

public class CotacaoFornecedor : BaseEntity
{
    public Guid CotacaoId { get; set; }
    public Guid FornecedorId { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal ValorFrete { get; set; }
    public int PrazoEntregaDias { get; set; }
    public string? CondicaoPagamento { get; set; }
    public bool Selecionada { get; set; }
}
