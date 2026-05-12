using Empresa360.Domain.Common;

namespace Empresa360.Domain.Entities.Estoque;

public class Estoque : BaseEmpresaEntity
{
    public Guid ProdutoId { get; set; }
    public Guid DepositoId { get; set; }
    public Guid? LoteId { get; set; }
    public string? Localizacao { get; set; }
    public decimal Saldo { get; set; }
    public decimal SaldoReservado { get; set; }
    public decimal SaldoDisponivel => Saldo - SaldoReservado;
}
