using Empresa360.Domain.Common;
using Empresa360.Domain.Entities.Cadastro;
using Empresa360.Domain.Entities.Comercial;
using Empresa360.Domain.Entities.Compras;
using Empresa360.Domain.Entities.Controladoria;
using Empresa360.Domain.Entities.Estoque;
using Empresa360.Domain.Entities.Financeiro;
using Empresa360.Domain.Entities.Fiscal;
using Empresa360.Domain.Entities.Producao;
using Empresa360.Domain.Entities.RH;
using Microsoft.EntityFrameworkCore;

namespace Empresa360.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Empresa> Empresas { get; }
    DbSet<Usuario> Usuarios { get; }
    DbSet<Perfil> Perfis { get; }
    DbSet<Permissao> Permissoes { get; }
    DbSet<Departamento> Departamentos { get; }
    DbSet<Produto> Produtos { get; }
    DbSet<CategoriaProduto> CategoriasProduto { get; }
    DbSet<Fornecedor> Fornecedores { get; }
    DbSet<Cliente> Clientes { get; }
    DbSet<Lead> Leads { get; }
    DbSet<PedidoVenda> PedidosVenda { get; }
    DbSet<ItemPedidoVenda> ItensPedidoVenda { get; }
    DbSet<PropostaComercial> PropostasComerciais { get; }
    DbSet<Domain.Entities.Estoque.Estoque> Estoques { get; }
    DbSet<MovimentoEstoque> MovimentosEstoque { get; }
    DbSet<Lote> Lotes { get; }
    DbSet<Deposito> Depositos { get; }
    DbSet<ContaReceber> ContasReceber { get; }
    DbSet<ContaPagar> ContasPagar { get; }
    DbSet<Boleto> Boletos { get; }
    DbSet<ContaBancaria> ContasBancarias { get; }
    DbSet<TransacaoBancaria> TransacoesBancarias { get; }
    DbSet<ConciliacaoBancaria> ConciliacoesBancarias { get; }
    DbSet<NotaFiscal> NotasFiscais { get; }
    DbSet<XMLFiscal> XMLsFiscais { get; }
    DbSet<OrdemProducao> OrdensProducao { get; }
    DbSet<ItemOrdemProducao> ItensOrdemProducao { get; }
    DbSet<FichaTecnica> FichasTecnicas { get; }
    DbSet<ItemFichaTecnica> ItensFichaTecnica { get; }
    DbSet<ApontamentoProducao> ApontamentosProducao { get; }
    DbSet<Colaborador> Colaboradores { get; }
    DbSet<RegistroPonto> RegistrosPonto { get; }
    DbSet<FolhaPagamento> FolhasPagamento { get; }
    DbSet<PedidoCompra> PedidosCompra { get; }
    DbSet<ItemPedidoCompra> ItensPedidoCompra { get; }
    DbSet<SolicitacaoCompra> SolicitacoesCompra { get; }
    DbSet<Cotacao> Cotacoes { get; }
    DbSet<CotacaoFornecedor> CotacoesFornecedor { get; }
    DbSet<CentroCusto> CentrosCusto { get; }
    DbSet<RateioCusto> RateiosCusto { get; }
    DbSet<DREGerencial> DREsGerenciais { get; }
    DbSet<Auditoria> Auditorias { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
