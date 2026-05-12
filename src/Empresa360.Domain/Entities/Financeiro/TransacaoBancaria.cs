using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Financeiro;

public class TransacaoBancaria : BaseEmpresaEntity
{
    public Guid ContaBancariaId { get; set; }
    public DateTime DataTransacao { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public TipoTransacaoBancaria Tipo { get; set; }
    public bool Conciliado { get; set; }
}
