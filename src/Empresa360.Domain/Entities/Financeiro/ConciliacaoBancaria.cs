using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Financeiro;

public class ConciliacaoBancaria : BaseEntity
{
    public Guid TransacaoBancariaId { get; set; }
    public Guid? ContaReceberId { get; set; }
    public Guid? ContaPagarId { get; set; }
    public StatusConciliacao Status { get; set; } = StatusConciliacao.Pendente;
    public DateTime DataConciliacao { get; set; } = DateTime.UtcNow;
}
