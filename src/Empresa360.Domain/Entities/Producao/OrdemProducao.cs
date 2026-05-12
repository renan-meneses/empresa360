using Empresa360.Domain.Common;
using Empresa360.Domain.Enums;

namespace Empresa360.Domain.Entities.Producao;

public class OrdemProducao : BaseEmpresaEntity
{
    public string Numero { get; set; } = string.Empty;
    public Guid ProdutoId { get; set; }
    public Guid FichaTecnicaId { get; set; }
    public Guid? PedidoVendaId { get; set; }
    public decimal QuantidadePrevista { get; set; }
    public decimal QuantidadeProduzida { get; set; }
    public decimal QuantidadeRefugo { get; set; }
    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;
    public DateTime? DataPrevistaConclusao { get; set; }
    public DateTime? DataConclusao { get; set; }
    public StatusOrdemProducao Status { get; set; } = StatusOrdemProducao.Planejada;
    public decimal CustoMPPrevisto { get; set; }
    public decimal CustoMPReal { get; set; }
    public decimal CustoMODPrevisto { get; set; }
    public decimal CustoMODReal { get; set; }
    public decimal CustoMaquinaPrevisto { get; set; }
    public decimal CustoMaquinaReal { get; set; }
    public decimal CustoIndiretoPrevisto { get; set; }
    public decimal CustoIndiretoReal { get; set; }
    public decimal CustoTotalPrevisto => CustoMPPrevisto + CustoMODPrevisto + CustoMaquinaPrevisto + CustoIndiretoPrevisto;
    public decimal CustoTotalReal => CustoMPReal + CustoMODReal + CustoMaquinaReal + CustoIndiretoReal;
    public ICollection<ItemOrdemProducao> Insumos { get; set; } = new List<ItemOrdemProducao>();
    public ICollection<ApontamentoProducao> Apontamentos { get; set; } = new List<ApontamentoProducao>();
}
