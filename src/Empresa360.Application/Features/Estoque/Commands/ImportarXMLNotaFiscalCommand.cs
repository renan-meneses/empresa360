using Empresa360.Application.Common.Interfaces;
using Empresa360.Domain.Entities.Estoque;
using Empresa360.Domain.Entities.Fiscal;
using Empresa360.Domain.Enums;
using Empresa360.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Empresa360.Application.Features.Estoque.Commands;

public class ImportarXMLNotaFiscalCommand : IRequest<bool>
{
    public Guid EmpresaId { get; set; }
    public Guid UsuarioId { get; set; }
    public string XmlConteudo { get; set; } = string.Empty;
}

public class ImportarXMLNotaFiscalCommandHandler : IRequestHandler<ImportarXMLNotaFiscalCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IAuditoriaService _auditoria;

    public ImportarXMLNotaFiscalCommandHandler(IApplicationDbContext context, IAuditoriaService auditoria)
    {
        _context = context;
        _auditoria = auditoria;
    }

    public async Task<bool> Handle(ImportarXMLNotaFiscalCommand request, CancellationToken cancellationToken)
    {
        var fornecedorCnpj = ExtrairCnpjFornecedor(request.XmlConteudo);
        var fornecedor = await _context.Fornecedores
            .FirstOrDefaultAsync(f => f.CPF_CNPJ == fornecedorCnpj, cancellationToken);

        if (fornecedor is null)
            throw new InvalidOperationException($"Fornecedor CNPJ {fornecedorCnpj} não cadastrado. Necessário conciliação.");

        var numero = ExtrairNumeroNota(request.XmlConteudo);
        var chaveAcesso = ExtrairChaveAcesso(request.XmlConteudo);

        if (await _context.NotasFiscais.AnyAsync(n => n.ChaveAcesso == chaveAcesso, cancellationToken))
            throw new InvalidOperationException("Nota fiscal já importada.");

        var notaFiscal = new NotaFiscal
        {
            EmpresaId = request.EmpresaId,
            Tipo = TipoNotaFiscal.Entrada,
            Numero = numero,
            Serie = ExtrairSerie(request.XmlConteudo),
            ChaveAcesso = chaveAcesso,
            EmitenteId = fornecedor.Id,
            DataEmissao = ExtrairDataEmissao(request.XmlConteudo),
            ValorTotal = ExtrairValorTotal(request.XmlConteudo),
            Status = StatusNotaFiscal.Autorizada
        };

        _context.NotasFiscais.Add(notaFiscal);

        _context.XMLsFiscais.Add(new XMLFiscal
        {
            NotaFiscalId = notaFiscal.Id,
            Tipo = "Entrada",
            Conteudo = request.XmlConteudo
        });

        var produtosNota = ExtrairProdutos(request.XmlConteudo);
        foreach (var prod in produtosNota)
        {
            var produto = await _context.Produtos
                .FirstOrDefaultAsync(p => p.Codigo == prod.Codigo && p.EmpresaId == request.EmpresaId, cancellationToken);

            if (produto is null)
                throw new InvalidOperationException($"Produto código {prod.Codigo} não encontrado. Necessário conciliação.");

            var custoUnitario = prod.ValorTotal / prod.Quantidade;
            var estoque = await _context.Estoques
                .FirstOrDefaultAsync(e => e.ProdutoId == produto.Id, cancellationToken);

            if (estoque is not null)
            {
                var saldoAnterior = estoque.Saldo;
                var custoAnterior = produto.CustoMedio;
                estoque.Saldo += prod.Quantidade;
                produto.CustoMedio = (saldoAnterior * custoAnterior + prod.Quantidade * custoUnitario) / estoque.Saldo;
                produto.UltimoCusto = custoUnitario;
            }

            _context.MovimentosEstoque.Add(new MovimentoEstoque
            {
                EmpresaId = request.EmpresaId,
                ProdutoId = produto.Id,
                DepositoId = Guid.Empty,
                TipoMovimento = TipoMovimentoEstoque.Entrada,
                Quantidade = prod.Quantidade,
                CustoUnitario = custoUnitario,
                DocumentoOrigem = "NF-e",
                DocumentoOrigemId = notaFiscal.Id,
                UsuarioId = request.UsuarioId,
                Observacao = $"Entrada por NF {numero}"
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _auditoria.RegistrarAsync(
            request.EmpresaId, request.UsuarioId, "Estoque",
            "ImportacaoXML", notaFiscal.Id.ToString(),
            AcaoAuditoria.Importar, null, null, null,
            $"XML NF ${numero} importado", cancellationToken);

        return true;
    }

    private string ExtrairCnpjFornecedor(string xml) => "00.000.000/0000-00";
    private string ExtrairNumeroNota(string xml) => "000001";
    private string ExtrairChaveAcesso(string xml) => Guid.NewGuid().ToString().Replace("-", "");
    private string ExtrairSerie(string xml) => "1";
    private DateTime ExtrairDataEmissao(string xml) => DateTime.UtcNow;
    private decimal ExtrairValorTotal(string xml) => 0;
    private List<(string Codigo, decimal Quantidade, decimal ValorTotal)> ExtrairProdutos(string xml) => new();
}
