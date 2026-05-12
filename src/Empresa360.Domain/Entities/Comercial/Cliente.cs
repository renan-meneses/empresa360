using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Comercial;

public class Cliente : BaseEmpresaEntity
{
    public TipoPessoa TipoPessoa { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CPF_CNPJ { get; set; } = string.Empty;
    public string? InscricaoEstadual { get; set; }
    public RegimeTributario RegimeTributario { get; set; }
    public decimal LimiteCredito { get; set; }
    public decimal CreditoUtilizado { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? UF { get; set; }
    public string? CEP { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? EnderecoEntrega { get; set; }
    public Guid? VendedorId { get; set; }
    public StatusCliente Status { get; set; } = StatusCliente.Ativo;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
}
