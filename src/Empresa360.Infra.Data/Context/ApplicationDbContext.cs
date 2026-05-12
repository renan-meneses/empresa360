using Empresa360.Application.Common.Interfaces;
using Empresa360.Domain.Interfaces;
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

namespace Empresa360.Infra.Data.Context;

public class ApplicationDbContext : DbContext, IApplicationDbContext, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<Permissao> Permissoes => Set<Permissao>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<CategoriaProduto> CategoriasProduto => Set<CategoriaProduto>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<PedidoVenda> PedidosVenda => Set<PedidoVenda>();
    public DbSet<ItemPedidoVenda> ItensPedidoVenda => Set<ItemPedidoVenda>();
    public DbSet<PropostaComercial> PropostasComerciais => Set<PropostaComercial>();
    public DbSet<Domain.Entities.Estoque.Estoque> Estoques => Set<Domain.Entities.Estoque.Estoque>();
    public DbSet<MovimentoEstoque> MovimentosEstoque => Set<MovimentoEstoque>();
    public DbSet<Lote> Lotes => Set<Lote>();
    public DbSet<Deposito> Depositos => Set<Deposito>();
    public DbSet<ContaReceber> ContasReceber => Set<ContaReceber>();
    public DbSet<ContaPagar> ContasPagar => Set<ContaPagar>();
    public DbSet<Boleto> Boletos => Set<Boleto>();
    public DbSet<ContaBancaria> ContasBancarias => Set<ContaBancaria>();
    public DbSet<TransacaoBancaria> TransacoesBancarias => Set<TransacaoBancaria>();
    public DbSet<ConciliacaoBancaria> ConciliacoesBancarias => Set<ConciliacaoBancaria>();
    public DbSet<NotaFiscal> NotasFiscais => Set<NotaFiscal>();
    public DbSet<XMLFiscal> XMLsFiscais => Set<XMLFiscal>();
    public DbSet<OrdemProducao> OrdensProducao => Set<OrdemProducao>();
    public DbSet<ItemOrdemProducao> ItensOrdemProducao => Set<ItemOrdemProducao>();
    public DbSet<FichaTecnica> FichasTecnicas => Set<FichaTecnica>();
    public DbSet<ItemFichaTecnica> ItensFichaTecnica => Set<ItemFichaTecnica>();
    public DbSet<ApontamentoProducao> ApontamentosProducao => Set<ApontamentoProducao>();
    public DbSet<Colaborador> Colaboradores => Set<Colaborador>();
    public DbSet<RegistroPonto> RegistrosPonto => Set<RegistroPonto>();
    public DbSet<FolhaPagamento> FolhasPagamento => Set<FolhaPagamento>();
    public DbSet<PedidoCompra> PedidosCompra => Set<PedidoCompra>();
    public DbSet<ItemPedidoCompra> ItensPedidoCompra => Set<ItemPedidoCompra>();
    public DbSet<SolicitacaoCompra> SolicitacoesCompra => Set<SolicitacaoCompra>();
    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();
    public DbSet<CotacaoFornecedor> CotacoesFornecedor => Set<CotacaoFornecedor>();
    public DbSet<CentroCusto> CentrosCusto => Set<CentroCusto>();
    public DbSet<RateioCusto> RateiosCusto => Set<RateioCusto>();
    public DbSet<DREGerencial> DREsGerenciais => Set<DREGerencial>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.DataCriacao = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.DataAlteracao = DateTime.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
