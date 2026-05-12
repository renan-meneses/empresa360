using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Controladoria;

public class DREGerencial : BaseEmpresaEntity
{
    public string Periodo { get; set; } = string.Empty;
    public decimal ReceitaBruta { get; set; }
    public decimal Deduzoes { get; set; }
    public decimal ReceitaLiquida => ReceitaBruta - Deduzoes;
    public decimal CMV { get; set; }
    public decimal LucroBruto => ReceitaLiquida - CMV;
    public decimal DespesasOperacionais { get; set; }
    public decimal EBITDA => LucroBruto - DespesasOperacionais;
    public decimal ResultadoFinanceiro { get; set; }
    public decimal ResultadoAntesIR => EBITDA + ResultadoFinanceiro;
    public decimal Impostos { get; set; }
    public decimal ResultadoLiquido => ResultadoAntesIR - Impostos;
    public Guid? CentroCustoId { get; set; }
}
