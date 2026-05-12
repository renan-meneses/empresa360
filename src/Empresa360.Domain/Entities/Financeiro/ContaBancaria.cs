using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Financeiro;

public class ContaBancaria : BaseEmpresaEntity
{
    public string CodigoBanco { get; set; } = string.Empty;
    public string NomeBanco { get; set; } = string.Empty;
    public string Agencia { get; set; } = string.Empty;
    public string Conta { get; set; } = string.Empty;
    public string Digito { get; set; } = string.Empty;
    public string? Pix { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativo { get; set; } = true;
}
