using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Cadastro;

public class Fornecedor : BaseEmpresaEntity
{
    public TipoPessoa TipoPessoa { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CPF_CNPJ { get; set; } = string.Empty;
    public string? InscricaoEstadual { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? UF { get; set; }
    public string? CEP { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Contato { get; set; }
    public int PrazoMedioEntrega { get; set; }
    public decimal Avaliacao { get; set; }
    public bool Ativo { get; set; } = true;
}
