namespace Empresa360.Domain.Enums;

public enum TipoPessoa { Fisica, Juridica }
public enum RegimeTributario { SimplesNacional, LucroPresumido, LucroReal }
public enum StatusCliente { Ativo, Inativo, Bloqueado }
public enum EtapaFunil { Prospect, Qualificado, Proposta, Negociacao, Fechado }
public enum StatusPedidoVenda { Pendente, Aprovado, Faturado, Cancelado }
public enum StatusReserva { Pendente, Reservado, Indisponivel }
public enum StatusProposta { Rascunho, Enviada, Aprovada, Recusada, Convertida }
public enum TipoMovimentoEstoque { Entrada, Saida, Transferencia, Ajuste }
public enum StatusOrdemProducao { Planejada, Liberada, EmProducao, Pausada, Concluida, Cancelada }
public enum StatusPedidoCompra { Pendente, Aprovado, Parcial, Recebido, Cancelado }
public enum TipoNotaFiscal { Entrada, Saida }
public enum StatusNotaFiscal { Autorizada, Cancelada, Denegada, Pendente }
public enum StatusTitulo { Aberto, Vencido, Pago, Cancelado }
public enum TipoTransacaoBancaria { Credito, Debito }
public enum StatusConciliacao { Automatica, Manual, Pendente, Divergente }
public enum TipoContrato { CLT, PJ, Estagio }
public enum SituacaoFolha { Calculado, Pago }
public enum TipoCusto { MOD, Material, Indireto, Maquina }
public enum AcaoAuditoria { Criar, Alterar, Excluir, Aprovar, Cancelar, Importar }
public enum TipoProduto { ProdutoAcabado, Insumo, MateriaPrima, Mercadoria }
public enum TipoCentroCusto { Administrativo, Producao, Comercial }
