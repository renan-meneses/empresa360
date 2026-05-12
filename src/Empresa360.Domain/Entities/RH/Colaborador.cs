using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.RH;

public class Colaborador : BaseEmpresaEntity
{
    public string Nome { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string? RG { get; set; }
    public DateTime? DataNascimento { get; set; }
    public string? Cargo { get; set; }
    public Guid SetorId { get; set; }
    public Guid CentroCustoId { get; set; }
    public DateTime DataAdmissao { get; set; }
    public DateTime? DataDemissao { get; set; }
    public TipoContrato TipoContrato { get; set; } = TipoContrato.CLT;
    public decimal SalarioBase { get; set; }
    public string? Funcao { get; set; }
    public string? CodigoCracha { get; set; }
    public new bool Ativo { get; set; } = true;
}
