const contas = [
  { descricao: 'Tech Solutions Ltda', valor: 12500, vencimento: '15/05/2026', tipo: 'Receber', status: 'Aberto' },
  { descricao: 'Fornecedor Aço Brasil', valor: 8400, vencimento: '18/05/2026', tipo: 'Pagar', status: 'Aberto' },
  { descricao: 'Comercial ABC S/A', valor: 3200, vencimento: '10/05/2026', tipo: 'Receber', status: 'Vencido' },
  { descricao: 'Folha de Pagamento', valor: 45000, vencimento: '20/05/2026', tipo: 'Pagar', status: 'Aberto' },
];

const statusColor: Record<string, string> = {
  Aberto: 'bg-blue-100 text-blue-800',
  Vencido: 'bg-red-100 text-red-800',
  Pago: 'bg-emerald-100 text-emerald-800',
};

export function Financeiro() {
  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Financeiro</h1>
        <p className="mt-1 text-sm text-slate-500">Contas a pagar, receber, fluxo de caixa e conciliação</p>
      </div>

      <div className="grid grid-cols-4 gap-4">
        {[
          { label: 'A Receber (mês)', value: 'R$ 285.000', color: 'text-emerald-600' },
          { label: 'A Pagar (mês)', value: 'R$ 198.000', color: 'text-red-600' },
          { label: 'Saldo Projetado', value: 'R$ 87.000', color: 'text-blue-600' },
          { label: 'Inadimplência', value: '3,2%', color: 'text-amber-600' },
        ].map((kpi) => (
          <div key={kpi.label} className="rounded-xl border bg-white p-5 shadow-sm">
            <span className="text-sm font-medium text-slate-500">{kpi.label}</span>
            <p className={`mt-2 text-2xl font-bold ${kpi.color}`}>{kpi.value}</p>
          </div>
        ))}
      </div>

      <div className="rounded-xl border bg-white shadow-sm">
        <table className="w-full">
          <thead>
            <tr className="border-b border-slate-200 text-left text-sm font-medium text-slate-500">
              <th className="px-6 py-4">Descrição</th>
              <th className="px-6 py-4">Valor</th>
              <th className="px-6 py-4">Vencimento</th>
              <th className="px-6 py-4">Tipo</th>
              <th className="px-6 py-4">Status</th>
              <th className="px-6 py-4">Ações</th>
            </tr>
          </thead>
          <tbody>
            {contas.map((c, i) => (
              <tr key={i} className="border-b border-slate-100 text-sm last:border-0 hover:bg-slate-50">
                <td className="px-6 py-4 font-medium text-slate-900">{c.descricao}</td>
                <td className="px-6 py-4">R$ {c.valor.toLocaleString()}</td>
                <td className="px-6 py-4">{c.vencimento}</td>
                <td className="px-6 py-4">
                  <span className={`font-medium ${c.tipo === 'Receber' ? 'text-emerald-600' : 'text-red-600'}`}>
                    {c.tipo}
                  </span>
                </td>
                <td className="px-6 py-4">
                  <span className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-medium ${statusColor[c.status]}`}>
                    {c.status}
                  </span>
                </td>
                <td className="px-6 py-4">
                  <button className="text-sm text-emerald-600 hover:text-emerald-800">Baixar</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
