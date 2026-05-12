using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Producao;

public class ApontamentoProducao : BaseEntity
{
    public Guid OrdemProducaoId { get; set; }
    public Guid? ColaboradorId { get; set; }
    public DateTime DataApontamento { get; set; } = DateTime.UtcNow;
    public decimal HorasTrabalhadas { get; set; }
    public decimal QuantidadeProduzida { get; set; }
    public decimal QuantidadeRefugo { get; set; }
    public string? Operacao { get; set; }
    public Guid? CentroCustoId { get; set; }
    public string? Observacao { get; set; }
}
