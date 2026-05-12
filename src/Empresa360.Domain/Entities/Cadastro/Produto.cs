using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Cadastro;

public class Produto : BaseEmpresaEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public Guid CategoriaId { get; set; }
    public string NCM { get; set; } = string.Empty;
    public string? CEST { get; set; }
    public string UnidadeMedida { get; set; } = string.Empty;
    public TipoProduto Tipo { get; set; }
    public decimal PrecoVenda { get; set; }
    public decimal CustoMedio { get; set; }
    public decimal UltimoCusto { get; set; }
    public decimal EstoqueMinimo { get; set; }
    public decimal EstoqueMaximo { get; set; }
    public decimal PontoRessuprimento { get; set; }
    public string? CodigoBarras { get; set; }
    public string? ImagemUrl { get; set; }
    public decimal Peso { get; set; }
    public decimal Comprimento { get; set; }
    public decimal Largura { get; set; }
    public decimal Altura { get; set; }
}
