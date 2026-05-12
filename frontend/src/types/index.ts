export interface Empresa {
  id: string;
  razaoSocial: string;
  nomeFantasia: string;
  cnpj: string;
  regimeTributario: string;
  ativo: boolean;
}

export interface Usuario {
  id: string;
  empresaId: string;
  nome: string;
  email: string;
  perfilId: string;
  perfilNome?: string;
  ativo: boolean;
}

export interface Perfil {
  id: string;
  nome: string;
  descricao?: string;
  isAdmin: boolean;
}

export interface Cliente {
  id: string;
  empresaId: string;
  tipoPessoa: string;
  nome: string;
  cpfCnpj: string;
  inscricaoEstadual?: string;
  limiteCredito: number;
  creditoUtilizado: number;
  telefone?: string;
  email?: string;
  status: string;
  dataCadastro: string;
}

export interface Produto {
  id: string;
  empresaId: string;
  codigo: string;
  nome: string;
  descricao?: string;
  categoriaId: string;
  ncm: string;
  unidadeMedida: string;
  tipo: string;
  precoVenda: number;
  custoMedio: number;
  estoqueMinimo: number;
  estoqueMaximo: number;
  pontoRessuprimento: number;
}

export interface PedidoVenda {
  id: string;
  empresaId: string;
  clienteId: string;
  clienteNome?: string;
  vendedorId: string;
  vendedorNome?: string;
  numero: string;
  dataEmissao: string;
  condicaoPagamento?: string;
  valorTotal: number;
  valorDesconto: number;
  percentualDesconto: number;
  status: string;
  itens?: ItemPedidoVenda[];
}

export interface ItemPedidoVenda {
  id: string;
  pedidoVendaId: string;
  produtoId: string;
  produtoNome?: string;
  quantidade: number;
  precoUnitario: number;
  percentualDesconto: number;
  valorTotal: number;
  statusReserva: string;
}

export interface OrdemProducao {
  id: string;
  empresaId: string;
  numero: string;
  produtoId: string;
  produtoNome?: string;
  fichaTecnicaId: string;
  pedidoVendaId?: string;
  quantidadePrevista: number;
  quantidadeProduzida: number;
  status: string;
  dataAbertura: string;
  custoTotalPrevisto: number;
  custoTotalReal: number;
}

export interface DashboardData {
  receitaMes: number;
  despesasMes: number;
  lucroEstimado: number;
  margemContribuicao: number;
  cicloCaixa: number;
  giroEstoque: number;
  pedidosPendentes: number;
  ordensProducaoAtraso: number;
  contasVencidas: number;
  contasPagarSemana: number;
  produtosAbaixoEstoqueMinimo: number;
}
