# Empresa 360 — Plataforma de Gestão Integrada

**Versão:** 1.0  
**Status:** Documento de Visão do Produto  
**Classificação:** Interno — Desenvolvimento

---

## 1. Objetivo do Projeto

O **Empresa 360** é uma plataforma de gestão integrada com o objetivo de centralizar todas as operações de uma empresa em uma única base de dados, eliminando planilhas isoladas, reduzindo retrabalho e garantindo que cada departamento alimente automaticamente o próximo.

### Benefícios-chave

- Centralização de dados operacionais, financeiros, fiscais, comerciais, produtivos e administrativos.
- Eliminação de controles paralelos em planilhas.
- Automação de fluxos entre departamentos.
- Redução de erros manuais.
- Rastreabilidade completa de pedidos, estoque, produção, faturamento, cobrança e custos.
- Tomada de decisão baseada em dados em tempo real.
- Visão 360º da empresa — do lead ao recebimento financeiro e apuração de resultado.

---

## 2. Visão Geral da Plataforma

O sistema é uma plataforma modular e integrada composta pelos seguintes módulos:

| # | Módulo | Função Principal |
|---|--------|------------------|
| 1 | Vendas & CRM | Gestão do funil comercial e relacionamento com clientes |
| 2 | Suprimentos & Estoque | Controle de saldos, custos e movimentações de mercadorias |
| 3 | Produção / PCP | Planejamento e execução da produção industrial |
| 4 | Financeiro | Contas a pagar/receber, fluxo de caixa e conciliação |
| 5 | Fiscal / Faturamento | Emissão de NF-e, armazenamento de XML e obrigações fiscais |
| 6 | RH & Departamento Pessoal | Gestão de colaboradores, ponto, folha e produtividade |
| 7 | Compras | Solicitação, cotação e pedidos de compra |
| 8 | Logística / WMS | Separação, conferência, expedição e rastreamento |
| 9 | Controladoria e Centros de Custo | Rateio, DRE e análise de margem |
| 10 | BI / Indicadores Gerenciais | Dashboards, KPIs e relatórios executivos |
| 11 | Administração, Usuários e Permissões | Segurança, perfis e auditoria |

Todos os módulos compartilham uma única base de dados relacional, garantindo que uma informação inserida em qualquer módulo esteja imediatamente disponível para os demais.

---

## 3. Módulos Funcionais

### 3.A. Módulo de Vendas & CRM

#### Funcionalidades

- Cadastro de leads, prospects e clientes.
- Funil comercial com etapas configuráveis (prospecção, qualificação, proposta, negociação, fechamento).
- Registro de atividades comerciais (e-mails, ligações, reuniões).
- Histórico completo de contatos e interações.
- Propostas comerciais com itens, quantidades, preços e condições.
- Conversão de proposta em pedido de venda.
- Cadastro de condições de pagamento (à vista, parcelado, entrada + saldo).
- Cadastro de itens vendidos com consulta automática de estoque.
- Reserva de estoque para pedidos aprovados.
- Aprovação de descontos conforme alçada configurada.
- Envio automático dos dados para Financeiro, Fiscal, Estoque e Produção.

#### Regras de Negócio

- Pedido só pode ser aprovado se o cliente estiver ativo (status = `Ativo`).
- Sistema deve verificar limite de crédito do cliente antes de aprovar.
- Sistema deve validar disponibilidade de estoque no momento da aprovação.
- Quando não houver estoque suficiente, sistema deve sugerir compra (com base em fornecedores cadastrados) ou produção (se houver ficha técnica).
- Descontos acima do limite do vendedor devem exigir aprovação de gestor ou diretor.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Lead qualificado | Lead com dados mínimos validados e atribuído a vendedor |
| Proposta comercial | Documento com itens, valores, validade e condições |
| Pedido de venda | Pedido aprovado com itens reservados |
| Previsão de entrega | Data estimada baseada em estoque ou produção |
| Reserva de estoque | Itens bloqueados para o pedido |
| Dados para faturamento | Informações enviadas ao módulo Fiscal |

---

### 3.B. Módulo de Suprimentos & Estoque

#### Funcionalidades

- Cadastro de produtos, insumos, matérias-primas e mercadorias.
- Controle de saldo por depósito, lote, validade e localização física.
- Entrada de mercadorias por importação de XML da nota fiscal do fornecedor.
- Atualização automática de custo médio ponderado.
- Controle de estoque mínimo, máximo e ponto de ressuprimento.
- Inventário físico (cíclico e geral).
- Movimentações de entrada, saída, transferência e ajuste.
- Rastreamento de lote e validade.
- Alertas para produtos próximos ao vencimento.
- Integração com Compras, Produção, Vendas e Financeiro.

#### Regras de Negócio

- Ao importar XML, sistema deve validar: fornecedor (CNPJ), produtos (código/NCM), valores (base de cálculo, ICMS, IPI).
- Produtos sem vínculo automático devem entrar em fila de conciliação manual.
- Custo médio deve ser recalculado a cada entrada: `CustoMédio = (SaldoAnterior * CustoAnterior + QtdEntrada * CustoEntrada) / (SaldoAnterior + QtdEntrada)`.
- Quando estoque atingir o ponto de ressuprimento, gerar alerta automático para Compras.
- Não permitir saldo negativo sem permissão específica de perfil autorizado.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Saldo atualizado | Quantidade disponível por produto/depósito |
| Custo médio atualizado | Novo custo médio pós-entrada |
| Alerta de ressuprimento | Notificação para Compras |
| Inventário consolidado | Relatório de divergências e acuracidade |
| Histórico de movimentações | Log completo de todas as transações |

---

### 3.C. Módulo de Produção / PCP

#### Funcionalidades

- Transformação de pedidos de venda em ordens de produção (OP).
- Planejamento de produção por demanda (make-to-order).
- Cadastro de ficha técnica / BOM (Bill of Materials) com insumos, quantidades e tempos.
- Cadastro de roteiro de produção (sequência de operações e máquinas).
- Apontamento de consumo de matéria-prima.
- Apontamento de horas-máquina.
- Apontamento de mão de obra.
- Controle de status da OP.
- Baixa automática de insumos no estoque.
- Entrada automática do produto acabado.
- Cálculo de custo de fabricação (matéria-prima + mão de obra + máquina + indiretos).
- Integração com Estoque, Vendas, Compras, RH e Controladoria.

#### Status da Ordem de Produção

| Status | Descrição |
|--------|-----------|
| Planejada | OP criada, aguardando liberação |
| Liberada | OP autorizada para produção |
| Em produção | Insumos sendo consumidos, operação em andamento |
| Pausada | Produção interrompida temporariamente |
| Concluída | Todos os apontamentos finalizados, produto acabado |
| Cancelada | OP cancelada, insumos estornados |

#### Regras de Negócio

- OP só pode ser liberada se houver insumos disponíveis ou autorização de produção parcial.
- Consumo real deve ser comparado com consumo previsto (ficha técnica).
- Perdas e refugos devem ser registrados separadamente.
- Ao concluir OP, produto acabado deve entrar no estoque automaticamente.
- Custo de fabricação deve ser enviado para Controladoria.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Ordem de Produção | Documento com itens a produzir, insumos e roteiro |
| Baixa de matéria-prima | Movimentação de saída dos insumos do estoque |
| Apontamento produtivo | Registro de horas e quantidades produzidas |
| Custo de fabricação | Custo real da OP (matéria-prima + MOD + máquina) |
| Produto acabado em estoque | Entrada automática no saldo |

---

### 3.D. Módulo Financeiro

#### Funcionalidades

- Contas a receber (títulos gerados por vendas, boletos, recebimentos diversos).
- Contas a pagar (títulos gerados por compras, despesas, folha).
- Fluxo de caixa (projeção diária/semanal/mensal).
- Emissão e controle de boletos bancários.
- Controle de recebimentos (baixa manual e automática).
- Controle de pagamentos (agendamento e baixa).
- Conciliação bancária por importação de OFX.
- Centro de custo vinculado a cada lançamento.
- Plano de contas (estrutura hierárquica).
- Provisões financeiras (folha, encargos, impostos).
- Relatórios financeiros (fluxo de caixa, DRE financeiro, aging).
- Integração com Vendas, Compras, Fiscal, RH e Controladoria.

#### Regras de Negócio

- Ao faturar uma venda, gerar automaticamente título(s) no contas a receber com base nas condições de pagamento.
- Ao registrar uma compra, gerar título(s) no contas a pagar.
- OFX importado: conciliação automática quando valor, data e descrição coincidirem com títulos.
- Divergências devem ir para tela de conciliação manual.
- Títulos vencidos devem gerar alerta para o financeiro e para o comercial.
- Baixas financeiras devem atualizar o fluxo de caixa projetado.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Boleto | Arquivo remessa ou PDF para pagamento |
| Títulos a receber | Lista de contas a receber com vencimentos |
| Títulos a pagar | Lista de compromissos financeiros |
| Fluxo de caixa atualizado | Projeção de entradas e saídas |
| Conciliação bancária | OFX conciliado com títulos |
| Relatórios financeiros | Extratos, aging, DRE financeiro |

---

### 3.E. Módulo Fiscal / Faturamento

#### Funcionalidades

- Emissão de NF-e com validação de regras fiscais.
- Geração e armazenamento de XML (entrada e saída).
- Cancelamento de NF-e (dentro do prazo legal).
- Carta de correção eletrônica (CC-e).
- Envio automático de XML por e-mail ao cliente.
- Integração com certificado digital (A1 ou A3).
- Parametrização fiscal por produto (NCM, CST, CSOSN, CFOP), cliente (regime tributário), operação e UF.
- Integração com Contas a Receber e Estoque.

#### Regras de Negócio

- Pedido aprovado pode ser faturado conforme permissão do usuário.
- Ao emitir NF-e, sistema deve gerar XML assinado e DANFE em PDF.
- NF-e autorizada (status `Autorizada`) deve gerar movimentação fiscal e financeira.
- NF-e cancelada deve estornar impactos (estoque, título financeiro) quando permitido.
- Sistema deve armazenar XML de entrada e saída em repositório seguro.

#### Outputs

| Output | Descrição |
|--------|-----------|
| NF-e autorizada | Nota fiscal eletrônica com protocolo SEFAZ |
| XML | Arquivo XML assinado digitalmente |
| DANFE | PDF para acompanhamento de mercadoria |
| Registro fiscal | Movimentação contábil fiscal |
| Título financeiro | Conta a receber gerada automaticamente |

---

### 3.F. Módulo de RH & Departamento Pessoal

#### Funcionalidades

- Cadastro de colaboradores (dados pessoais, funcionais, bancários, dependentes).
- Controle de cargos, setores e centros de custo.
- Gestão de ponto (registro de jornada, horas extras, banco de horas).
- Banco de horas (saldo positivo/negativo, compensação).
- Controle de produtividade por setor e colaborador.
- Provisão de folha de pagamento (salários, proventos, descontos).
- Provisão de encargos (INSS, FGTS, IRRF).
- Controle de férias (programação, concessão, pagamento).
- Controle de afastamentos (licenças, atestados, férias).
- Rateio de custos de pessoal por centro de custo.
- Integração com Produção, Financeiro e Controladoria.

#### Regras de Negócio

- Horas trabalhadas devem ser vinculadas ao setor e centro de custo.
- Custos de pessoal devem ser rateados entre produção e administrativo conforme regra configurada.
- Produtividade deve poder ser medida por colaborador, equipe e setor.
- Provisões de folha devem impactar o fluxo financeiro previsto.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Espelho de ponto | Registro detalhado da jornada |
| Provisão de folha | Valores provisionados de salários e encargos |
| Rateio de pessoal | Custos distribuídos por centro de custo |
| Indicadores de produtividade | Métricas por colaborador/setor |

---

### 3.G. Módulo de Compras

#### Funcionalidades

- Solicitação de compra (manual ou automática por ressuprimento).
- Cotação com múltiplos fornecedores.
- Aprovação por alçada (valor, urgência, tipo de produto).
- Pedido de compra emitido ao fornecedor vencedor.
- Recebimento de mercadoria com conferência.
- Integração com XML de entrada (pedido vs. nota fiscal).
- Histórico de preços por fornecedor.
- Avaliação de fornecedores (prazo, qualidade, preço).

#### Regras de Negócio

- Solicitações podem ser geradas manualmente ou automaticamente por ponto de ressuprimento.
- Compras acima de determinado valor devem exigir aprovação de gestor/diretor.
- Pedido de compra deve ser conciliado com XML da nota fiscal no recebimento.
- Divergência entre pedido e nota (quantidade, preço, produto) deve gerar alerta e bloquear entrada.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Solicitação de compra | Requisição interna de suprimentos |
| Cotação | Comparativo de preços entre fornecedores |
| Pedido de compra | Ordem de compra emitida |
| Entrada fiscal | XML validado e estoque atualizado |
| Título a pagar | Conta a pagar gerada automaticamente |

---

### 3.H. Módulo de Logística / WMS

#### Funcionalidades

- Separação de pedidos (picking).
- Picking list por rota, prioridade ou localização.
- Conferência de itens separados vs. pedido.
- Expedição com validação final.
- Controle de localização física no estoque (endereçamento).
- Romaneio de entrega.
- Status de envio (separando, conferido, expedido, entregue).
- Integração com Vendas, Estoque e Fiscal.

#### Regras de Negócio

- Pedido faturado deve gerar demanda de separação automaticamente.
- Separação deve respeitar lote, validade e localização (FIFO recomendado).
- Produtos divergentes na conferência devem bloquear expedição.
- Após expedição, atualizar status do pedido para "Expedido".

#### Outputs

| Output | Descrição |
|--------|-----------|
| Picking list | Lista de itens a separar por pedido |
| Conferência de separação | Validação dos itens separados |
| Romaneio | Documento de transporte e entrega |
| Status logístico | Histórico de status do pedido |
| Pedido expedido | Pedido marcado como expedido no sistema |

---

### 3.I. Módulo de Controladoria e Centros de Custo

#### Funcionalidades

- Cadastro de centros de custo (estrutura hierárquica por departamento, projeto, unidade).
- Rateio de despesas (diretas e indiretas) com regras configuráveis.
- Apuração de margem por produto (receita - custos diretos).
- Apuração de resultado por setor, centro de custo e projeto.
- Custo de produção completo (MP + MOD + máquina + indiretos).
- DRE gerencial (Receita Líquida, CMV, Despesas, EBITDA, Resultado).
- Análise de margem de contribuição.
- Integração com Financeiro, Produção, RH e Vendas.

#### Regras de Negócio

- Custos diretos devem ser vinculados automaticamente ao produto ou pedido.
- Custos indiretos devem ser rateados conforme regra configurada (percentual, horas, volume).
- Sistema deve permitir visão de resultado por: produto, cliente, vendedor, setor, centro de custo.

#### Outputs

| Output | Descrição |
|--------|-----------|
| Custo real do produto | Custo total (diretos + indiretos rateados) |
| Margem de contribuição | Receita - Custos Variáveis |
| DRE gerencial | Demonstração de resultado por período |
| Resultado por centro de custo | Lucro/prejuízo por unidade de negócio |
| Relatórios de rentabilidade | Análise de margem e retorno |

---

## 4. Fluxos Integrados

### Fluxo 1: Venda até Recebimento

```
Lead → Cliente → Proposta → Pedido → Estoque → Faturamento → NF-e → Contas a Receber → Logística → Baixa Estoque → Recebimento → Conciliação → Margem
```

| Etapa | Módulo | Ação |
|-------|--------|------|
| 1 | CRM | Cadastro de lead |
| 2 | CRM | Conversão em cliente |
| 3 | Vendas | Geração de proposta |
| 4 | Vendas | Aprovação e criação do pedido |
| 5 | Estoque | Consulta de disponibilidade |
| 6 | Estoque | Reserva de itens (se houver) |
| 7 | Compras/PCP | Demanda de compra ou produção (se sem estoque) |
| 8 | Fiscal | Faturamento do pedido |
| 9 | Financeiro | Geração de contas a receber e boleto |
| 10 | Logística | Geração de picking list |
| 11 | Estoque | Baixa de mercadoria |
| 12 | Financeiro | Recebimento e conciliação OFX |
| 13 | Controladoria | Cálculo da margem real da venda |

### Fluxo 2: Compra até Estoque

```
Ressuprimento → Alerta Compras → Solicitação → Cotação → Aprovação → Pedido → Recebimento → XML → Validação → Estoque → Custo Médio → Contas a Pagar
```

| Etapa | Módulo | Ação |
|-------|--------|------|
| 1 | Estoque | Identificação do ponto de ressuprimento |
| 2 | Compras | Alerta automático gerado |
| 3 | Compras | Criação da solicitação de compra |
| 4 | Compras | Cotação com fornecedores |
| 5 | Compras | Aprovação da melhor condição |
| 6 | Compras | Emissão do pedido de compra |
| 7 | Logística | Recebimento da mercadoria |
| 8 | Fiscal | Importação do XML da NF |
| 9 | Estoque | Validação pedido × nota × fornecedor |
| 10 | Estoque | Atualização do saldo |
| 11 | Estoque | Recálculo do custo médio |
| 12 | Financeiro | Geração do título a pagar |
| 13 | Controladoria | Atualização do custo do produto |

### Fluxo 3: Pedido sob Demanda até Produção

```
Pedido (sem estoque) → OP → Ficha Técnica → Insumos → Liberação → Consumo → Apontamento → Baixa Insumos → Produto Acabado → Custo → Faturamento → Expedição
```

| Etapa | Módulo | Ação |
|-------|--------|------|
| 1 | Vendas | Pedido de venda sem estoque disponível |
| 2 | PCP | Geração da ordem de produção |
| 3 | PCP | Consulta da ficha técnica (BOM) |
| 4 | Estoque | Disponibilidade de insumos |
| 5 | PCP | Liberação da OP |
| 6 | Produção | Consumo de matéria-prima |
| 7 | Produção | Apontamento de horas-máquina e MOD |
| 8 | Estoque | Baixa dos insumos |
| 9 | Estoque | Entrada do produto acabado |
| 10 | Controladoria | Cálculo do custo real de fabricação |
| 11 | Fiscal | Faturamento do pedido |
| 12 | Logística | Expedição |

### Fluxo 4: RH até Custo Gerencial

```
Jornada → Horas por Setor → Provisão Folha → Rateio CC → Custo MOD → Controladoria → Resultado
```

| Etapa | Módulo | Ação |
|-------|--------|------|
| 1 | RH | Registro de jornada dos colaboradores |
| 2 | RH | Cálculo de horas por setor/centro de custo |
| 3 | DP | Geração da provisão de folha e encargos |
| 4 | Controladoria | Rateio dos custos por centro de custo |
| 5 | Produção | Apropriação do custo de mão de obra |
| 6 | Controladoria | Cálculo do resultado por setor |

---

## 5. Matriz de Responsabilidades

| Etapa | Departamento | Módulo | Entrada | Saída | Integração Automática |
|-------|-------------|--------|---------|-------|----------------------|
| Prospecção | Comercial | CRM | Dados do lead | Lead qualificado | Vendas |
| Elaboração de proposta | Comercial | Vendas | Lead qualificado | Proposta comercial | CRM |
| Aprovação de pedido | Comercial | Vendas | Proposta aprovada | Pedido de venda | Estoque, Financeiro, Fiscal |
| Consulta de estoque | Almoxarifado | Estoque | Pedido de venda | Disponibilidade / Reserva | Vendas |
| Separação de pedido | Logística | WMS | Pedido faturado | Picking list | Estoque |
| Faturamento | Fiscal | Faturamento | Pedido aprovado | NF-e e XML | Financeiro, Estoque |
| Cobrança | Financeiro | Contas a Receber | NF-e autorizada | Boleto / título | Conciliação bancária |
| Produção | PCP | Ordem de Produção | Pedido sob demanda | OP liberada | Estoque, Controladoria |
| Compra | Compras | Suprimentos | Alerta de ressuprimento | Pedido de compra | Estoque, Financeiro |
| Registro de ponto | RH | RH/DP | Jornada registrada | Provisão de folha | Controladoria |
| Apuração de resultado | Controladoria | Controladoria | Todos os custos e receitas | DRE gerencial | Todos os módulos |

---

## 6. Indicadores de Sucesso / KPIs

### Comerciais

| KPI | Fórmula | Frequência |
|-----|---------|------------|
| Taxa de conversão lead → cliente | Clientes / Leads × 100 | Mensal |
| Ticket médio | Receita Total / Nº Pedidos | Mensal |
| Ciclo de vendas | Data fechamento - Data primeiro contato | Média mensal |
| CAC (Custo de Aquisição) | Investimento comercial / Clientes conquistados | Mensal |
| Receita por vendedor | Soma receita / Vendedor | Mensal |
| Taxa de propostas aprovadas | Propostas aprovadas / Propostas emitidas × 100 | Mensal |

### Estoque e Suprimentos

| KPI | Fórmula | Frequência |
|-----|---------|------------|
| Giro de estoque | Custo das Vendas / Estoque Médio | Mensal |
| Estoque parado | Dias sem movimentação por item | Quinzenal |
| Ruptura de estoque | Dias sem saldo disponível | Semanal |
| Acuracidade de inventário | Qtd contada / Qtd sistema × 100 | Mensal |
| Custo médio por produto | Média ponderada conforme entradas | Contínuo |
| Produtos abaixo do ponto de ressuprimento | Saldo ≤ Ponto Ressuprimento | Diário |

### Produção

| KPI | Fórmula | Frequência |
|-----|---------|------------|
| Eficiência produtiva | Horas padrão / Horas reais × 100 | Por OP |
| Consumo previsto vs. realizado | Qtd real / Qtd prevista × 100 | Por OP |
| Horas-máquina utilizadas | Soma horas-máquina apontadas | Diário |
| Índice de refugo | Qtd refugo / Qtd produzida × 100 | Por lote |
| Custo real de fabricação | MP + MOD + Máquina + Indiretos | Por OP |
| Tempo médio de produção | Data fim - Data início | Média mensal |

### Financeiro

| KPI | Fórmula | Frequência |
|-----|---------|------------|
| Ciclo de caixa | PMR + PME - PMP | Mensal |
| Inadimplência | Títulos vencidos / Total a receber × 100 | Semanal |
| Fluxo de caixa previsto vs. realizado | Diferença entre projetado e executado | Diário |
| Prazo médio de recebimento (PMR) | (Duplicatas a Receber / Receita) × Dias | Mensal |
| Prazo médio de pagamento (PMP) | (Fornecedores / Compras) × Dias | Mensal |
| Contas vencidas | Total em aberto com data < hoje | Diário |

### RH

| KPI | Fórmula | Frequência |
|-----|---------|------------|
| Absenteísmo | Horas ausentes / Horas totais × 100 | Mensal |
| Banco de horas | Saldo positivo/negativo por colaborador | Mensal |
| Custo de pessoal por CC | Total gasto rateado | Mensal |
| Produtividade por colaborador | Unidades produzidas / Horas trabalhadas | Mensal |
| Horas extras | Total horas extras no período | Mensal |

### Controladoria

| KPI | Fórmula | Frequência |
|-----|---------|------------|
| Margem de contribuição | (Receita - Custos Variáveis) / Receita × 100 | Mensal |
| Margem por produto | (Preço - Custo Unitário) / Preço × 100 | Mensal |
| Margem por cliente | (Receita Cliente - Custos) / Receita × 100 | Mensal |
| Resultado por CC | Receitas CC - Custos CC | Mensal |
| DRE gerencial | Estrutura completa de resultado | Mensal |
| Ponto de equilíbrio | Custos Fixos / Margem de Contribuição % | Mensal |

---

## 7. Perfis de Usuário e Permissões

### Tabela de Perfis

| Perfil | Descrição |
|--------|-----------|
| Administrador Geral | Acesso total ao sistema, incluindo configurações |
| Diretor | Visão consolidada, aprovações de alto valor |
| Gestor Comercial | Gerencia equipe, aprova descontos intermediários |
| Vendedor | Cadastra leads, propostas, pedidos |
| Comprador | Solicita e aprova compras dentro da alçada |
| Estoquista | Movimenta estoque, realiza inventário |
| Operador de Produção | Aponta produção, consome insumos |
| Analista Financeiro | Gerencia contas a pagar/receber, conciliação |
| Analista Fiscal | Emite e cancela NF-e, gerencia XML |
| RH/DP | Cadastra colaboradores, folha, ponto |
| Controller | Acessa DRE, margens, centros de custo |
| Auditor | Acesso somente leitura a todas as informações e logs |

### Matriz de Permissões

| Ação | Admin | Diretor | Gestor Com. | Vendedor | Comprador | Estoquista | Operador | Financ. | Fiscal | RH | Controller | Auditor |
|------|-------|---------|-------------|----------|-----------|------------|----------|---------|--------|----|------------|---------|
| Cadastrar lead | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Converter lead em cliente | ✓ | ✓ | ✓ | Limitado | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Aprovar desconto ≤ 5% | ✓ | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Aprovar desconto > 5% e ≤ 15% | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Aprovar desconto > 15% | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Aprovar compra ≤ R$ 5.000 | ✓ | ✓ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Aprovar compra ≤ R$ 50.000 | ✓ | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Aprovar compra > R$ 50.000 | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Emitir NF-e | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Cancelar NF-e | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ |
| Ajustar estoque manualmente | ✓ | ✗ | ✗ | ✗ | ✗ | Limitado | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Visualizar financeiro | ✓ | ✓ | Parcial | ✗ | Parcial | ✗ | ✗ | ✓ | ✗ | ✗ | ✓ | Leitura |
| Acessar folha de pagamento | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✓ | Parcial | Leitura |
| Exportar relatórios | ✓ | ✓ | ✓ | Limitado | ✓ | Limitado | ✗ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Configurar permissões | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ |
| Visualizar auditoria | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | ✗ | Leitura |

---

## 8. Regras de Alçada e Aprovação

### Desconto em Pedido de Venda

| Faixa de Desconto | Aprovador |
|-------------------|-----------|
| Até 5% | Vendedor |
| 5,01% a 15% | Gestor Comercial |
| Acima de 15% | Diretor |

### Valor de Compra

| Faixa de Valor | Aprovador |
|----------------|-----------|
| Até R$ 5.000 | Comprador |
| R$ 5.001 a R$ 50.000 | Gerente |
| Acima de R$ 50.000 | Diretoria |

### Ajuste de Estoque

| Tipo de Ajuste | Aprovador |
|----------------|-----------|
| Ajuste por divergência de inventário | Estoquista (com justificativa) |
| Ajuste manual sem inventário | Gestor de Estoque / Diretor |
| Ajuste de produto perecível vencido | Estoquista |

### Cancelamento de Pedido

| Situação | Aprovador |
|----------|-----------|
| Pedido pendente | Vendedor |
| Pedido com reserva de estoque | Gestor Comercial |
| Pedido já faturado | Diretor + Fiscal (NF-e) |

### Crédito do Cliente

| Situação | Aprovador |
|----------|-----------|
| Dentro do limite cadastrado | Automático |
| Acima do limite (até 30% acima) | Gestor Comercial |
| Acima do limite (> 30%) | Diretor / Comitê de Crédito |

### Pagamento Fora do Prazo

| Dias de Atraso | Aprovador |
|----------------|-----------|
| Até 30 dias | Analista Financeiro |
| 31 a 90 dias | Gestor Financeiro |
| Acima de 90 dias | Diretor |

### Produção sem Insumo Completo

| Situação | Aprovador |
|----------|-----------|
| Falta de insumo com previsão de chegada ≤ 3 dias | Gestor de Produção |
| Falta de insumo sem previsão | Diretor Industrial |
| Produção parcial (rendimento menor) | Gestor de Produção |

---

## 9. Modelo de Dados Inicial

### Empresa

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| RazaoSocial | string | Razão social |
| NomeFantasia | string | Nome fantasia |
| CNPJ | string | CNPJ (formato XX.XXX.XXX/XXXX-XX) |
| InscricaoEstadual | string | Inscrição estadual |
| RegimeTributario | enum | Simples Nacional, Lucro Presumido, Lucro Real |
| Logradouro | string | Endereço completo |
| Ativo | bool | Se a empresa está ativa |

### Usuário

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Nome | string | Nome completo |
| Email | string | Login / e-mail |
| SenhaHash | string | Hash da senha |
| PerfilId | Guid | FK → Perfil |
| Ativo | bool | Se está ativo |

### Perfil

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| Nome | string | Nome do perfil |
| Descricao | string | Descrição |
| IsAdmin | bool | Se é administrador |

### Permissão

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| PerfilId | Guid | FK → Perfil |
| Modulo | string | Nome do módulo |
| Recurso | string | Nome do recurso |
| Ler | bool | Permissão de leitura |
| Escrever | bool | Permissão de escrita |
| Excluir | bool | Permissão de exclusão |
| Aprovar | bool | Permissão de aprovação |

### Departamento

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Nome | string | Nome do departamento |
| CentroCustoId | Guid? | FK → CentroCusto (opcional) |

### Centro de Custo

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Codigo | string | Código hierárquico |
| Nome | string | Nome do centro de custo |
| CentroCustoPaiId | Guid? | FK → CentroCusto (hierarquia) |
| Tipo | enum | Administrativo, Produção, Comercial |

### Cliente

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| TipoPessoa | enum | Física, Jurídica |
| Nome | string | Nome ou Razão Social |
| CPF_CNPJ | string | CPF ou CNPJ |
| InscricaoEstadual | string | Inscrição estadual |
| RegimeTributario | enum | Simples, Presumido, Real |
| LimiteCredito | decimal | Limite de crédito concedido |
| EnderecoEntrega | string | Endereço padrão de entrega |
| VendedorId | Guid? | FK → Usuário |
| Status | enum | Ativo, Inativo, Bloqueado |
| DataCadastro | datetime | Data de cadastro |

### Lead

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Nome | string | Nome do contato |
| Email | string | E-mail |
| Telefone | string | Telefone |
| Origem | string | Site, indicação, telefone, etc. |
| EtapaFunil | enum | Prospect, Qualificado, Proposta, Negociação, Fechado |
| VendedorId | Guid | FK → Usuário (responsável) |
| ValorEstimado | decimal? | Potencial estimado |
| DataConversao | datetime? | Quando virou cliente |
| ClienteId | Guid? | FK → Cliente (quando convertido) |

### Produto

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Codigo | string | Código interno |
| Nome | string | Nome do produto |
| Descricao | string | Descrição detalhada |
| CategoriaId | Guid | FK → CategoriaProduto |
| NCM | string | Nomenclatura Comum do Mercosul |
| CEST | string? | Código Especificador da Substituição Tributária |
| UnidadeMedida | string | UN, KG, M, L, etc. |
| Tipo | enum | Produto Acabado, Insumo, Matéria-Prima, Mercadoria |
| PrecoVenda | decimal | Preço de venda |
| CustoMedio | decimal | Custo médio atual |
| EstoqueMinimo | decimal | Quantidade mínima |
| EstoqueMaximo | decimal | Quantidade máxima |
| PontoRessuprimento | decimal | Ponto que dispara alerta |
| Ativo | bool | Se está ativo |

### Categoria de Produto

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| Nome | string | Nome da categoria |
| CategoriaPaiId | Guid? | FK → CategoriaProduto |

### Fornecedor

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| TipoPessoa | enum | Física, Jurídica |
| Nome | string | Nome ou Razão Social |
| CPF_CNPJ | string | CPF ou CNPJ |
| InscricaoEstadual | string | Inscrição estadual |
| PrazoMedioEntrega | int | Dias médios para entrega |
| Avaliacao | decimal | Nota média (0-10) |
| Ativo | bool | Se está ativo |

### Pedido de Venda

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| ClienteId | Guid | FK → Cliente |
| VendedorId | Guid | FK → Usuário |
| Numero | string | Número do pedido |
| DataEmissao | datetime | Data de emissão |
| CondicaoPagamento | string | Descrição da condição |
| ValorTotal | decimal | Valor total do pedido |
| ValorDesconto | decimal | Valor do desconto |
| PercentualDesconto | decimal | % de desconto |
| Status | enum | Pendente, Aprovado, Faturado, Cancelado |
| MotivoCancelamento | string? | Se cancelado |
| AprovadorId | Guid? | Quem aprovou |

### Item do Pedido de Venda

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| PedidoVendaId | Guid | FK → PedidoVenda |
| ProdutoId | Guid | FK → Produto |
| Quantidade | decimal | Quantidade |
| PrecoUnitario | decimal | Preço unitário |
| PercentualDesconto | decimal | % desconto no item |
| ValorTotal | decimal | Quantidade × Preço - Desconto |
| StatusReserva | enum | Pendente, Reservado, Indisponível |

### Proposta Comercial

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| LeadId | Guid? | FK → Lead |
| ClienteId | Guid? | FK → Cliente |
| VendedorId | Guid | FK → Usuário |
| Numero | string | Número da proposta |
| DataEmissao | datetime | Data de emissão |
| Validade | datetime | Data de validade |
| Status | enum | Rascunho, Enviada, Aprovada, Recusada, Convertida |
| ValorTotal | decimal | Valor total |

### Estoque

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| ProdutoId | Guid | FK → Produto |
| DepositoId | Guid | FK → Deposito |
| LoteId | Guid? | FK → Lote |
| Localizacao | string? | Endereço físico (corredor-prateleira) |
| Saldo | decimal | Quantidade disponível |
| SaldoReservado | decimal | Quantidade reservada |
| SaldoDisponivel | decimal | Saldo - SaldoReservado |

### Movimento de Estoque

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| ProdutoId | Guid | FK → Produto |
| DepositoId | Guid | FK → Deposito |
| TipoMovimento | enum | Entrada, Saída, Transferência, Ajuste |
| Quantidade | decimal | Quantidade movimentada |
| CustoUnitario | decimal | Custo no momento da movimentação |
| DocumentoOrigem | string | NF, OP, Pedido, etc. |
| DocumentoOrigemId | Guid | Id do documento de origem |
| UsuarioId | Guid | FK → Usuário |
| DataMovimento | datetime | Data/hora |
| Observacao | string? | Observação |

### Lote

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Codigo | string | Código do lote |
| DataFabricacao | datetime? | Data de fabricação |
| DataValidade | datetime? | Data de validade |
| NotaFiscalEntrada | string? | NF de origem |

### Ordem de Produção

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Numero | string | Número da OP |
| ProdutoId | Guid | FK → Produto (produto acabado) |
| FichaTecnicaId | Guid | FK → FichaTecnica |
| PedidoVendaId | Guid? | FK → PedidoVenda (origem) |
| QuantidadePrevista | decimal | Quantidade a produzir |
| QuantidadeProduzida | decimal | Quantidade produzida |
| QuantidadeRefugo | decimal | Perda/refugo |
| DataAbertura | datetime | Data de criação |
| DataPrevistaConclusao | datetime | Previsão |
| DataConclusao | datetime? | Data real de conclusão |
| Status | enum | Planejada, Liberada, EmProducao, Pausada, Concluída, Cancelada |
| CustoMPPrevisto | decimal | Custo matéria-prima previsto |
| CustoMPReal | decimal | Custo matéria-prima real |
| CustoMODPrevisto | decimal | Mão de obra prevista |
| CustoMODReal | decimal | Mão de obra real |
| CustoMaquinaPrevisto | decimal | Horas-máquina previstas |
| CustoMaquinaReal | decimal | Horas-máquina reais |

### Item da Ordem de Produção (Insumos)

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| OrdemProducaoId | Guid | FK → OrdemProducao |
| ProdutoId | Guid | FK → Produto (insumo) |
| QuantidadePrevista | decimal | Quantidade conforme ficha técnica |
| QuantidadeReal | decimal | Quantidade realmente consumida |
| CustoUnitario | decimal | Custo no momento do consumo |

### Ficha Técnica (BOM)

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| ProdutoId | Guid | FK → Produto (produto acabado) |
| Versao | string | Número da versão |
| Nome | string | Nome da ficha técnica |
| Ativo | bool | Se é a versão ativa |
| TempoProducaoEstimado | decimal | Horas estimadas |
| DataCriacao | datetime | Data de criação |

### Item da Ficha Técnica

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| FichaTecnicaId | Guid | FK → FichaTecnica |
| ProdutoId | Guid | FK → Produto (insumo) |
| Quantidade | decimal | Quantidade necessária |
| UnidadeMedida | string | Unidade |
| PercentualPerda | decimal | % estimado de perda |

### Pedido de Compra

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| FornecedorId | Guid | FK → Fornecedor |
| Numero | string | Número do pedido |
| DataEmissao | datetime | Data de emissão |
| CondicaoPagamento | string | Condição negociada |
| ValorTotal | decimal | Valor total |
| Status | enum | Pendente, Aprovado, Parcial, Recebido, Cancelado |
| AprovadorId | Guid? | FK → Usuário |

### Item do Pedido de Compra

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| PedidoCompraId | Guid | FK → PedidoCompra |
| ProdutoId | Guid | FK → Produto |
| Quantidade | decimal | Quantidade |
| PrecoUnitario | decimal | Preço unitário |
| QuantidadeRecebida | decimal | Já recebido |

### Nota Fiscal

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Tipo | enum | Entrada, Saída |
| Numero | string | Número da NF |
| Serie | string | Série |
| ChaveAcesso | string | Chave de 44 dígitos |
| EmitenteId | Guid | FK → Fornecedor (entrada) ou Empresa (saída) |
| DestinatarioId | Guid | FK → Cliente (saída) ou Empresa (entrada) |
| DataEmissao | datetime | Data de emissão |
| DataAutorizacao | datetime? | Data de autorização SEFAZ |
| ValorTotal | decimal | Valor total |
| Status | enum | Autorizada, Cancelada, Denegada, Pendente |
| Protocolo | string? | Protocolo SEFAZ |
| PedidoCompraId | Guid? | FK → PedidoCompra |
| PedidoVendaId | Guid? | FK → PedidoVenda |

### XML Fiscal

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| NotaFiscalId | Guid | FK → NotaFiscal |
| Tipo | enum | Entrada, Saída |
| Conteudo | text | XML completo |
| CaminhoArquivo | string | Caminho no storage |

### Conta a Receber

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| ClienteId | Guid | FK → Cliente |
| PedidoVendaId | Guid? | FK → PedidoVenda |
| NotaFiscalId | Guid? | FK → NotaFiscal |
| NumeroTitulo | string | Número do título |
| Valor | decimal | Valor original |
| ValorRecebido | decimal | Valor efetivamente recebido |
| DataVencimento | datetime | Data de vencimento |
| DataPagamento | datetime? | Data do recebimento |
| Status | enum | Aberto, Vencido, Pago, Cancelado |
| Parcela | int | Número da parcela |
| BoletoId | Guid? | FK → Boleto |

### Conta a Pagar

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| FornecedorId | Guid? | FK → Fornecedor |
| PedidoCompraId | Guid? | FK → PedidoCompra |
| NotaFiscalId | Guid? | FK → NotaFiscal |
| CentroCustoId | Guid? | FK → CentroCusto |
| NumeroTitulo | string | Número do título |
| Valor | decimal | Valor original |
| ValorPago | decimal | Valor efetivamente pago |
| DataVencimento | datetime | Data de vencimento |
| DataPagamento | datetime? | Data do pagamento |
| Status | enum | Aberto, Vencido, Pago, Cancelado |

### Boleto

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| ContaReceberId | Guid | FK → ContaReceber |
| CodigoBarras | string | Linha digitável |
| NossoNumero | string | Nosso número |
| RemessaEnviada | bool | Se remessa foi enviada |
| DataEnvioRemessa | datetime? | Data de envio |

### Transação Bancária

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| ContaBancariaId | Guid | FK → ContaBancaria |
| DataTransacao | datetime | Data da transação |
| Descricao | string | Descrição no extrato |
| Valor | decimal | Valor (positivo = crédito, negativo = débito) |
| Tipo | enum | Credito, Debito |
| Conciliado | bool | Se foi conciliado |

### Conciliação Bancária

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| TransacaoBancariaId | Guid | FK → TransacaoBancaria |
| ContaReceberId | Guid? | FK → ContaReceber |
| ContaPagarId | Guid? | FK → ContaPagar |
| Status | enum | Automatica, Manual, Pendente, Divergente |
| DataConciliacao | datetime | Data da conciliação |

### Colaborador

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Nome | string | Nome completo |
| CPF | string | CPF |
| Cargo | string | Cargo |
| SetorId | Guid | FK → Departamento |
| CentroCustoId | Guid | FK → CentroCusto |
| DataAdmissao | datetime | Data de admissão |
| TipoContrato | enum | CLT, PJ, Estágio |
| SalarioBase | decimal | Salário base |
| Ativo | bool | Se está ativo |

### Registro de Ponto

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| ColaboradorId | Guid | FK → Colaborador |
| Data | datetime | Data do registro |
| HoraEntrada | datetime | Entrada |
| HoraSaidaAlmoco | datetime? | Saída almoço |
| HoraRetornoAlmoco | datetime? | Retorno almoço |
| HoraSaida | datetime? | Saída |
| HorasExtras | decimal | Horas extras no dia |
| BancoHoras | decimal | Saldo banco de horas |

### Folha de Pagamento

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Competencia | string | MM/AAAA |
| ColaboradorId | Guid | FK → Colaborador |
| SalarioBase | decimal | Salário base |
| HorasExtras | decimal | Valor horas extras |
| Proventos | decimal | Total proventos |
| Descontos | decimal | Total descontos |
| ValorLiquido | decimal | Líquido a pagar |
| INSS | decimal | INSS |
| FGTS | decimal | FGTS |
| IRRF | decimal | IRRF |
| Situacao | enum | Calculado, Pago |

### Apontamento de Produção

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| OrdemProducaoId | Guid | FK → OrdemProducao |
| ColaboradorId | Guid? | FK → Colaborador |
| DataApontamento | datetime | Data/hora |
| HorasTrabalhadas | decimal | Horas apontadas |
| QuantidadeProduzida | decimal | Qtd produzida |
| QuantidadeRefugo | decimal | Qtd refugo |
| Operacao | string | Operação realizada |
| CentroCustoId | Guid | FK → CentroCusto |
| Observacao | string? | Observação |

### Rateio de Custo

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| CentroCustoId | Guid | FK → CentroCusto |
| TipoCusto | enum | MOD, Material, Indireto, Maquina |
| Valor | decimal | Valor rateado |
| OrigemId | Guid | ID da origem (OP, pedido, folha) |
| OrigemTipo | string | Tabela de origem |
| Periodo | string | Mês/ano de competência |

### DRE Gerencial

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| Periodo | string | Mês/ano |
| ReceitaBruta | decimal | Receita bruta |
| Deduzoes | decimal | Impostos e deduções |
| ReceitaLiquida | decimal | Receita líquida |
| CMV | decimal | Custo mercadoria vendida |
| LucroBruto | decimal | Lucro bruto |
| DespesasOperacionais | decimal | Despesas administrativas/comerciais |
| EBITDA | decimal | Lucro antes juros/impostos/depreciação |
| ResultadoLiquido | decimal | Resultado final |
| CentroCustoId | Guid? | FK → CentroCusto (se por CC) |

### Auditoria

| Campo | Tipo | Descrição |
|-------|------|-----------|
| Id | Guid | Identificador único |
| EmpresaId | Guid | FK → Empresa |
| UsuarioId | Guid | FK → Usuário |
| Modulo | string | Módulo afetado |
| Entidade | string | Tabela/entidade |
| EntidadeId | string | ID do registro |
| Acao | enum | Criar, Alterar, Excluir, Aprovar, Cancelar |
| ValorAnterior | json | Valores anteriores |
| ValorNovo | json | Novos valores |
| IP | string | IP de origem |
| Motivo | string? | Motivo da alteração |
| Data | datetime | Data/hora |

---

## 10. Requisitos Não Funcionais

### Gerais

| Requisito | Descrição |
|-----------|-----------|
| Plataforma | Sistema web responsivo (desktop + mobile) |
| API | RESTful com versionamento semântico (/api/v1/, /api/v2/) |
| Documentação | Swagger/OpenAPI para toda a API |
| Arquitetura | Modular, baseada em microsserviços ou módulos DDD |
| Banco de dados | Relacional (PostgreSQL 16+ ou SQL Server 2022+) |
| Cache | Redis para consultas frequentes e sessões |
| Mensageria | RabbitMQ ou Azure Service Bus para eventos assíncronos |
| Armazenamento | S3, Azure Blob ou MinIO para XML, DANFE, anexos |
| Autenticação | JWT + OAuth2 / OpenID Connect |
| Autorização | RBAC (Role-Based Access Control) por perfil |
| Auditoria | Log obrigatório para todas as ações críticas |
| Logs | Estruturados (Serilog, OpenTelemetry) com correlação |
| Segurança | Criptografia AES-256 para dados sensíveis (senhas, CPF, dados bancários) |
| LGPD | Suporte a consentimento, exclusão lógica e anonimização |
| Performance | Consultas gerenciais com resposta ≤ 5s para até 5 anos de dados |
| Disponibilidade | 99.5% de uptime (janela de manutenção programada) |
| Escalabilidade | Horizontal para API, stateless, filas para processamento |
| Deploy | Docker e Kubernetes (orquestração) |
| Observabilidade | Métricas (Prometheus), tracing (OpenTelemetry), dashboards (Grafana) |
| Backup | Automático diário com retenção configurável |
| Idioma | Suporte a i18n desde o início (pt-BR padrão) |

---

## 11. Arquitetura Recomendada

### Stack Tecnológica

| Camada | Tecnologia |
|--------|-----------|
| Frontend | React + TypeScript + Tailwind CSS + Shadcn/ui |
| Mobile (opcional) | React Native (leitura, aprovações, apontamentos) |
| Backend | .NET 8+ com C# |
| API Gateway | YARP ou Ocelot (BFF Pattern) |
| Banco de dados | PostgreSQL 16 |
| Cache | Redis |
| Mensageria | RabbitMQ |
| Storage | MinIO (compatível S3) |
| Search (opcional) | Elasticsearch para consultas gerenciais |
| Auth | Keycloak ou IdentityServer |
| Monitoramento | Prometheus + Grafana + OpenTelemetry |
| CI/CD | GitHub Actions / Azure DevOps |
| Infra | Docker + Kubernetes |

### Estrutura de Projetos (Solution .NET)

```
Empresa360.sln
│
├── src/
│   ├── Empresa360.Api/                  # API REST (Controllers)
│   ├── Empresa360.Bff.Api/              # BFF (se houver diferentes frontends)
│   ├── Empresa360.Domain/               # Entidades, Value Objects, Enums, Interfaces
│   ├── Empresa360.Application/          # Casos de uso, CQRS (Commands, Queries), DTOs
│   ├── Empresa360.Infra.Data/           # EF Core DbContext, Repositories, Migrations
│   ├── Empresa360.Infra.Auth/           # JWT, RBAC, Identity
│   ├── Empresa360.Infra.Messaging/      # RabbitMQ publishers/consumers
│   ├── Empresa360.Infra.Storage/        # MinIO/S3 para arquivos
│   ├── Empresa360.Infra.External/       # Integrações SEFAZ, Bancos, Gateways
│   └── Empresa360.IoC/                  # Injeção de dependência centralizada
│
└── tests/
    ├── Empresa360.UnitTests/            # Testes unitários (xUnit + Moq)
    ├── Empresa360.IntegrationTests/     # Testes de integração
    └── Empresa360.E2ETests/             # Testes end-to-end
```

### Princípios Arquiteturais

- **DDD (Domain-Driven Design)**: Domínio rico com entidades, aggregates e value objects.
- **CQRS**: Separação entre comandos (escrita) e consultas (leitura). Commands com validação via FluentValidation. Queries otimizadas para leitura (Dapper + views materializadas para relatórios).
- **Event-Driven**: Eventos de domínio publicados no RabbitMQ para integração assíncrona entre módulos.
- **Repository Pattern**: Abstração de persistência com EF Core.
- **Unit of Work**: Transações por requisição.
- **Clean Architecture**: Dependências apontando para o centro (Domain).

---

## 12. Integrações Externas

| Integração | Finalidade | Tecnologia |
|------------|-----------|------------|
| SEFAZ | Emissão e cancelamento de NF-e | API SOAP / REST |
| Bancos | Remessa de boletos, retorno | CNAB 400/240 |
| Conciliação OFX | Importação de extratos bancários | OFX 2.0 / 2.1 |
| Gateway de Pagamento | Cartão de crédito, PIX, boleto registrado | API REST (ex: Stripe, PagSeguro) |
| Certificado Digital | Assinatura de XML NF-e | A1 (arquivo) ou A3 (token) |
| E-mail Transacional | Envio de XML, boletos, notificações | SMTP / SendGrid / AWS SES |
| WhatsApp / SMS | Notificações de cobrança, status de pedido | Twilio / Zenvia |
| Consulta CNPJ/CPF | Validação de dados cadastrais | ReceitaFederal / Serpro |
| API Correios | Cálculo de frete e CEP | API dos Correios |
| Leitor Código de Barras | WMS, recebimento, expedição | Dispositivo USB / Bluetooth |
| Sistema Contábil Externo | Exportação de lançamentos contábeis | API / Arquivo TXT |
| TOTVs / Protheus (opcional) | Integração legado | API / Middleware |

---

## 13. Telas Principais

### 1. Dashboard Executivo
Visão consolidada com cards e gráficos em tempo real: receita do mês, despesas, lucro estimado, margem de contribuição, ciclo de caixa, giro de estoque, pedidos pendentes, OP em atraso, contas vencidas, produtos abaixo do estoque mínimo, vendas por vendedor, resultado por CC.

### 2. CRM / Funil de Vendas
- Kanban com etapas configuráveis.
- Leads ao arrastar entre colunas.
- Detalhes do lead ao clicar (atividades, histórico, propostas).

### 3. Cadastro de Clientes
- Formulário completo com abas: Dados Gerais, Contatos, Endereços, Condições Comerciais, Histórico de Compras.

### 4. Cadastro de Produtos
- Abas: Dados Gerais, Fiscal (NCM, CEST, CST), Estoque (mínimo, máximo, ressuprimento), Ficha Técnica (se aplicável), Preços.

### 5. Pedido de Venda
- Cabeçalho: cliente, vendedor, condições de pagamento.
- Grid de itens: busca de produto, consulta estoque em tempo real, preço, desconto.
- Totais, descontos, botão de aprovação.
- Validações: limite de crédito, estoque, alçada de desconto.

### 6. Consulta de Estoque
- Filtros: produto, depósito, lote, validade.
- Grid com saldo, reservado, disponível, localização.
- Botão de acesso rápido ao movimento.

### 7. Importação de XML (Entrada)
- Upload do XML.
- Validação: fornecedor × produtos × valores.
- Fila de conciliação para produtos sem vínculo.
- Confirmação para gerar entrada no estoque.

### 8. Pedido de Compra
- Cabeçalho: fornecedor, condições.
- Grid de itens: produto, quantidade, preço.
- Status de recebimento.
- Histórico de cotações vinculado.

### 9. Ordem de Produção
- Cabeçalho: produto, ficha técnica, quantidades.
- Abas: Insumos (previsto × realizado), Apontamentos, Custo.
- Timeline de status.
- Botões: Liberar, Iniciar, Pausar, Concluir, Cancelar.

### 10. Apontamento de Produção
- Seleção de OP em andamento.
- Campos: quantidade produzida, refugo, horas-máquina, horas MOD, colaborador, observação.
- Registro em tempo real no estoque (baixa insumos).

### 11. Contas a Receber
- Grid com filtros: cliente, período, status.
- Ações: baixar título, emitir boleto, renegociar.
- Totais: aberto, vencido, recebido no mês.

### 12. Contas a Pagar
- Grid similar ao receber.
- Ações: agendar pagamento, baixar, prorrogar.

### 13. Conciliação Bancária
- Upload de OFX.
- Grid com transações do extrato.
- Sugestões de conciliação automática.
- Tela de conciliação manual para divergências.

### 14. Emissão de NF-e
- Seleção de pedido a faturar.
- Validação de dados fiscais.
- Preview do DANFE.
- Botão: Emitir.
- Após autorização: exibir protocolo, link para XML e DANFE.

### 15. Gestão de Ponto
- Calendário mensal.
- Registro de batidas por colaborador.
- Saldo de banco de horas.
- Aba de aprovação de horas extras.

### 16. Centros de Custo
- Estrutura em árvore.
- Rateio por percentual, horas ou valor fixo.
- Resultado acumulado por período.

### 17. Relatórios Gerenciais
- Lista de relatórios disponíveis.
- Filtros por período, departamento, centro de custo.
- Exportação para Excel, PDF e CSV.

### 18. Configurações de Permissões
- Grid de perfis × permissões.
- Checkboxes para cada módulo/recurso/ação.

### 19. Auditoria do Sistema
- Grid com filtros: módulo, usuário, data, ação.
- Modal de detalhes com valor anterior e novo (diff).

---

## 14. Dashboard Executivo

### Cards (Topo)

| Indicador | Descrição |
|-----------|-----------|
| Receita do Mês | Soma de contas a receber pagas no mês |
| Despesas do Mês | Soma de contas a pagar pagas no mês |
| Lucro Estimado | Receita - Despesas (mês corrente) |
| Margem de Contribuição | % média do período |
| Ciclo de Caixa | PMR + PME - PMP (dias) |
| Giro de Estoque | Vezes que o estoque girou no período |

### Gráficos

- **Linha**: Fluxo de caixa previsto × realizado (últimos 12 meses)
- **Barra**: Vendas por vendedor (mês atual)
- **Pizza**: Resultado por centro de custo
- **Barra horizontal**: Produtos abaixo do estoque mínimo
- **Indicadores**: Pedidos pendentes, OP em atraso, contas a receber vencidas, contas a pagar da semana

---

## 15. Relatórios Gerenciais

| Relatório | Descrição | Filtros |
|-----------|-----------|---------|
| Vendas por período | Total vendido em R$ e quantidade | Data, vendedor, cliente |
| Vendas por cliente | Histórico de compras por cliente | Cliente, período |
| Vendas por vendedor | Performance individual | Vendedor, período |
| Margem por produto | Receita - CMV - Custos diretos | Produto, período |
| Estoque atual | Saldo atual por produto/depósito | Depósito, categoria |
| Estoque mínimo | Produtos abaixo do mínimo | N/A |
| Validade de lotes | Lotes próximos ao vencimento | Dias para vencer |
| Compras por fornecedor | Histórico de compras e preços | Fornecedor, período |
| Produção por período | OPs concluídas, tempos, custos | Período, produto |
| Custo de produção | Detalhamento MP + MOD + Máquina | OP, período |
| Financeiro (Aging) | Títulos por faixa de vencimento | Cliente, fornecedor |
| Inadimplência | % e valor em atraso | Período |
| Fluxo de caixa | Projeção × realizado | Período |
| DRE gerencial | Receitas e despesas por CC | Período, CC |
| Produtividade | Unidades produzidas / horas trabalhadas | Setor, período |
| Auditoria | Log de ações críticas | Módulo, período, usuário |

---

## 16. Auditoria e Rastreabilidade

### Estrutura de Auditoria

Toda ação crítica deve registrar:

- **Usuário**: Quem executou a ação.
- **Timestamp**: Data e hora exata.
- **IP**: Endereço de origem.
- **Módulo**: Módulo do sistema afetado.
- **Entidade**: Tabela/alvo da ação.
- **Ação**: Criar, Alterar, Excluir, Aprovar, Cancelar, Importar.
- **Valor Anterior**: Snapshot JSON do estado anterior.
- **Valor Novo**: Snapshot JSON do novo estado.
- **Motivo**: Texto livre obrigatório para ações destrutivas.

### Eventos Criticamente Auditados

| Evento | Módulo | Motivo Obrigatório |
|--------|--------|-------------------|
| Alteração de preço de venda | Produtos | Sim |
| Aprovação de desconto acima da alçada | Vendas | Sim |
| Cancelamento de pedido de venda | Vendas | Sim |
| Cancelamento de NF-e | Fiscal | Sim |
| Ajuste manual de estoque | Estoque | Sim |
| Baixa manual de título financeiro | Financeiro | Sim |
| Alteração de centro de custo em lançamento | Controladoria | Sim |
| Alteração de permissão de usuário | Admin | Sim |
| Exclusão lógica de registro | Todos | Sim |
| Alteração de limite de crédito | Clientes | Sim |
| Alteração de custo médio manual | Estoque | Sim |
| Reprovação de proposta | Vendas | Não obrigatório |

---

## 17. Estratégia de Implementação

### Fase 1 — Fundação (Semanas 1-4)

**Objetivo**: Base do sistema pronta para receber os módulos funcionais.

- Setup do projeto (.NET, React, banco, infraestrutura).
- Cadastro de empresas e usuários.
- Perfis e permissões.
- Cadastro de clientes, fornecedores e produtos.
- Centros de custo e departamentos.
- Estrutura inicial de auditoria.
- CI/CD pipeline.

**Entregáveis**: Base funcional, API com Swagger, autenticação, CRUDs básicos.

### Fase 2 — Comercial e Estoque (Semanas 5-10)

**Objetivo**: Núcleo operacional funcionando.

- CRM (leads, funil, atividades).
- Propostas comerciais.
- Pedido de venda com validações (crédito, estoque, desconto).
- Consulta e reserva de estoque.
- Movimentações de estoque (entrada, saída, transferência, ajuste).
- Ponto de ressuprimento e alertas.
- Inventário físico.

**Entregáveis**: Ciclo lead → pedido → reserva completo.

### Fase 3 — Compras e XML (Semanas 11-15)

**Objetivo**: Gestão de suprimentos integrada.

- Solicitação de compra (manual + automática).
- Cotação com múltiplos fornecedores.
- Pedido de compra com aprovação por alçada.
- Importação de XML de NF de fornecedor.
- Conciliação pedido × nota fiscal.
- Entrada de mercadoria e atualização de custo médio.
- Avaliação de fornecedores.

**Entregáveis**: Ciclo compra → XML → estoque completo.

### Fase 4 — Financeiro e Fiscal (Semanas 16-22)

**Objetivo**: Gestão financeira e fiscal completa.

- Contas a receber (automaticamente de vendas).
- Contas a pagar (automaticamente de compras).
- Emissão de boletos (remessa CNAB).
- Fluxo de caixa.
- Conciliação bancária OFX.
- Emissão de NF-e (certificado digital, SEFAZ).
- Cancelamento e carta de correção.
- Armazenamento de XML.
- Dashboard financeiro.

**Entregáveis**: Ciclo faturamento → NF-e → título → recebimento → conciliação.

### Fase 5 — Produção / PCP (Semanas 23-28)

**Objetivo**: Gestão industrial completa.

- Ficha técnica / BOM.
- Ordem de produção a partir de pedido de venda.
- Apontamento de consumo, horas-máquina e MOD.
- Baixa automática de insumos.
- Entrada de produto acabado.
- Cálculo de custo de fabricação.
- Dashboard de produção.

**Entregáveis**: Ciclo OP → insumos → produção → produto acabado → custo.

### Fase 6 — RH, Controladoria e BI (Semanas 29-36)

**Objetivo**: Gestão estratégica e de pessoas.

- Gestão de ponto e banco de horas.
- Provisão de folha de pagamento e encargos.
- Rateio de custos por centro de custo.
- Apuração de margem por produto/cliente/vendedor.
- DRE gerencial.
- Indicadores executivos (dashboard).
- Relatórios avançados.
- Logística / WMS (separação, picking, expedição).

**Entregáveis**: Sistema completo com visão 360º.

---

## 18. Critérios de Aceite

| # | Critério | Módulo | Testável? |
|---|----------|--------|-----------|
| 1 | Vendedor consegue cadastrar lead e convertê-lo em pedido | CRM + Vendas | Sim |
| 2 | Pedido consulta estoque automaticamente ao adicionar item | Vendas | Sim |
| 3 | Sistema reserva estoque quando pedido é aprovado | Estoque | Sim |
| 4 | Sistema bloqueia pedido se cliente estiver inativo | Vendas | Sim |
| 5 | Sistema bloqueia pedido se ultrapassar limite de crédito | Vendas | Sim |
| 6 | Desconto acima da alçada do vendedor exige aprovação | Vendas | Sim |
| 7 | Sistema gera alerta quando produto atinge ponto de ressuprimento | Estoque | Sim |
| 8 | Importação de XML de fornecedor atualiza estoque e custo médio | Estoque | Sim |
| 9 | Produto sem vínculo no XML vai para fila de conciliação | Estoque | Sim |
| 10 | OP só é liberada se houver insumos disponíveis | PCP | Sim |
| 11 | OP baixa insumos automaticamente ao apontar consumo | PCP + Estoque | Sim |
| 12 | Conclusão da OP lança produto acabado no estoque | PCP + Estoque | Sim |
| 13 | Faturamento gera NF-e, XML e título financeiro | Fiscal + Financeiro | Sim |
| 14 | Cancelamento de NF-e estorna estoque e título quando permitido | Fiscal | Sim |
| 15 | Importação de OFX permite conciliação bancária automática | Financeiro | Sim |
| 16 | RH gera custos de pessoal por centro de custo | RH + Controladoria | Sim |
| 17 | Controladoria exibe margem de contribuição por produto | Controladoria | Sim |
| 18 | Controladoria exibe DRE gerencial por período | Controladoria | Sim |
| 19 | Pedido faturado gera picking list na logística | WMS | Sim |
| 20 | Todas as ações críticas geram registro de auditoria | Global | Sim |
| 21 | Usuário sem permissão não consegue executar ação | Admin | Sim |
| 22 | Sistema registra quem criou, alterou e excluiu cada registro | Global | Sim |

---

## 19. Entregáveis Esperados

Ao final do projeto, os seguintes artefatos devem ser produzidos:

| # | Entregável | Formato |
|---|-----------|---------|
| 1 | Documento de visão do produto | Este documento (README.md) |
| 2 | Lista de módulos funcionais | Seção 3 |
| 3 | Requisitos funcionais | Seções 3 e 4 |
| 4 | Requisitos não funcionais | Seção 10 |
| 5 | Fluxos integrados | Seção 4 |
| 6 | Matriz de responsabilidades | Seção 5 |
| 7 | Modelo de dados inicial | Seção 9 |
| 8 | Sugestão de arquitetura | Seção 11 |
| 9 | Roadmap de implementação | Seção 17 |
| 10 | Critérios de aceite | Seção 18 |
| 11 | Sugestão de backlog inicial | Seção 17 (fases) |
| 12 | Protótipo textual das telas principais | Seção 13 |

---

## 20. Backlog Inicial Sugerido (Azure DevOps / Jira)

### Épicos

1. **Fundação do Sistema**: Setup, autenticação, cadastros base, permissões, auditoria.
2. **Gestão Comercial**: CRM, propostas, pedidos, regras de desconto e crédito.
3. **Gestão de Estoque**: Saldos, movimentações, custo médio, XML, inventário.
4. **Gestão de Compras**: Solicitação, cotação, pedido, recebimento, avaliação de fornecedores.
5. **Gestão Financeira**: Contas a pagar/receber, boletos, fluxo de caixa, conciliação.
6. **Gestão Fiscal**: NF-e, XML, cancelamento, carta de correção.
7. **Gestão de Produção**: Ficha técnica, OP, apontamento, custo de fabricação.
8. **Gestão de RH/DP**: Ponto, folha, encargos, rateio.
9. **Controladoria e BI**: Centros de custo, DRE, margens, dashboards, relatórios.
10. **Logística / WMS**: Separação, conferência, expedição, romaneio.

### User Stories Exemplo (para Sprint 1)

| ID | História | Épico | Critério de Aceite |
|----|----------|-------|-------------------|
| US-001 | Como administrador, quero cadastrar uma empresa para que o sistema seja configurado | Fundação | CRUD empresa com validação de CNPJ |
| US-002 | Como administrador, quero cadastrar usuários com perfis para controlar acesso | Fundação | CRUD usuário com seleção de perfil |
| US-003 | Como administrador, quero configurar permissões por perfil para restringir acesso | Fundação | Grid perfil × permissão com checkboxes |
| US-004 | Como vendedor, quero cadastrar leads para acompanhar oportunidades | Gestão Comercial | CRUD lead com etapas do funil |
| US-005 | Como vendedor, quero registrar atividades no lead para histórico de contato | Gestão Comercial | Atividade vinculada ao lead |

---

## 21. Considerações Finais

O **Empresa 360** é um sistema de gestão integrada de grande porte, projetado para centralizar todas as operações empresariais em uma plataforma única, modular e escalável. A estratégia de implementação em fases permite entregar valor progressivamente, começando pelo núcleo operacional e evoluindo para as camadas de gestão e inteligência de negócio.

A arquitetura proposta (DDD + CQRS + Event-Driven + API REST) garante que o sistema seja:

- **Desacoplado**: módulos independentes que se comunicam via eventos.
- **Escalável**: cada componente pode escalar horizontalmente.
- **Auditável**: toda ação crítica é rastreada.
- **Integrável**: API REST documentada para integrações internas e externas.
- **Preparado para o futuro**: pronto para BI, machine learning e automações.

---

*Documento gerado como base para desenvolvimento. Revisar e ajustar conforme necessidades específicas do negócio.*
