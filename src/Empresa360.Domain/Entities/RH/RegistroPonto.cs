using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.RH;

public class RegistroPonto : BaseEntity
{
    public Guid ColaboradorId { get; set; }
    public DateTime Data { get; set; }
    public DateTime? HoraEntrada { get; set; }
    public DateTime? HoraSaidaAlmoco { get; set; }
    public DateTime? HoraRetornoAlmoco { get; set; }
    public DateTime? HoraSaida { get; set; }
    public decimal HorasExtras { get; set; }
    public decimal BancoHoras { get; set; }
    public string? Observacao { get; set; }
}
