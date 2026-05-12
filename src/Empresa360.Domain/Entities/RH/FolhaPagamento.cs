using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.RH;

public class FolhaPagamento : BaseEmpresaEntity
{
    public string Competencia { get; set; } = string.Empty;
    public Guid ColaboradorId { get; set; }
    public decimal SalarioBase { get; set; }
    public decimal HorasExtras { get; set; }
    public decimal Comissoes { get; set; }
    public decimal Proventos { get; set; }
    public decimal Descontos { get; set; }
    public decimal ValorLiquido { get; set; }
    public decimal INSS { get; set; }
    public decimal FGTS { get; set; }
    public decimal IRRF { get; set; }
    public SituacaoFolha Situacao { get; set; } = SituacaoFolha.Calculado;
}
