import { Plus } from 'lucide-react';

const ordens = [
  { id: 'OP-20260512-00001', produto: 'Cadeira Office', qtd: 50, status: 'Em produção', custo: 12500, data: '12/05/2026' },
  { id: 'OP-20260511-00002', produto: 'Mesa Executiva', qtd: 20, status: 'Planejada', custo: 8400, data: '11/05/2026' },
  { id: 'OP-20260510-00003', produto: 'Armário Alto', qtd: 15, status: 'Concluída', custo: 9600, data: '10/05/2026' },
  { id: 'OP-20260509-00004', produto: 'Estação de Trabalho', qtd: 30, status: 'Liberada', custo: 22000, data: '09/05/2026' },
];

const statusColor: Record<string, string> = {
  Planejada: 'bg-slate-100 text-slate-800',
  Liberada: 'bg-blue-100 text-blue-800',
  'Em produção': 'bg-amber-100 text-amber-800',
  Pausada: 'bg-orange-100 text-orange-800',
  Concluída: 'bg-emerald-100 text-emerald-800',
  Cancelada: 'bg-red-100 text-red-800',
};

export function Producao() {
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Produção / PCP</h1>
          <p className="mt-1 text-sm text-slate-500">Ordens de produção, apontamento e custos</p>
        </div>
        <button className="flex items-center gap-2 rounded-lg bg-emerald-600 px-4 py-2 text-sm font-medium text-white hover:bg-emerald-700">
          <Plus className="h-4 w-4" />
          Nova OP
        </button>
      </div>

      <div className="grid grid-cols-4 gap-4">
        {[
          { label: 'Planejadas', value: 5, color: 'text-slate-600' },
          { label: 'Em Produção', value: 3, color: 'text-amber-600' },
          { label: 'Concluídas (mês)', value: 18, color: 'text-emerald-600' },
          { label: 'Custo Total (mês)', value: 'R$ 187.500', color: 'text-blue-600' },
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
              <th className="px-6 py-4">OP</th>
              <th className="px-6 py-4">Produto</th>
              <th className="px-6 py-4">Qtd</th>
              <th className="px-6 py-4">Status</th>
              <th className="px-6 py-4">Custo</th>
              <th className="px-6 py-4">Data</th>
              <th className="px-6 py-4">Ações</th>
            </tr>
          </thead>
          <tbody>
            {ordens.map((op) => (
              <tr key={op.id} className="border-b border-slate-100 text-sm last:border-0 hover:bg-slate-50">
                <td className="px-6 py-4 font-medium text-slate-900">{op.id}</td>
                <td className="px-6 py-4 text-slate-600">{op.produto}</td>
                <td className="px-6 py-4">{op.qtd}</td>
                <td className="px-6 py-4">
                  <span className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-medium ${statusColor[op.status]}`}>
                    {op.status}
                  </span>
                </td>
                <td className="px-6 py-4">R$ {op.custo.toLocaleString()}</td>
                <td className="px-6 py-4">{op.data}</td>
                <td className="px-6 py-4">
                  <button className="text-sm text-emerald-600 hover:text-emerald-800">Apontar</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
