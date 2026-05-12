import { Plus, Search, Filter } from 'lucide-react';

const pedidos = [
  { id: 'PV-20260512-00001', cliente: 'Tech Solutions Ltda', vendedor: 'Carlos Silva', valor: 12500, status: 'Aprovado' },
  { id: 'PV-20260512-00002', cliente: 'Comercial ABC S/A', vendedor: 'Ana Oliveira', valor: 8400, status: 'Pendente' },
  { id: 'PV-20260511-00003', cliente: 'Indústria Nacional', vendedor: 'Carlos Silva', valor: 32000, status: 'Faturado' },
  { id: 'PV-20260511-00004', cliente: 'Distribuidora XYZ', vendedor: 'Marcos Santos', valor: 6100, status: 'Pendente' },
];

const statusColor: Record<string, string> = {
  Pendente: 'bg-amber-100 text-amber-800',
  Aprovado: 'bg-emerald-100 text-emerald-800',
  Faturado: 'bg-blue-100 text-blue-800',
  Cancelado: 'bg-red-100 text-red-800',
};

export function Vendas() {
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900">Vendas & CRM</h1>
          <p className="mt-1 text-sm text-slate-500">Gerencie pedidos de venda e oportunidades</p>
        </div>
        <button className="flex items-center gap-2 rounded-lg bg-emerald-600 px-4 py-2 text-sm font-medium text-white hover:bg-emerald-700">
          <Plus className="h-4 w-4" />
          Novo Pedido
        </button>
      </div>

      <div className="flex items-center gap-3">
        <div className="relative flex-1">
          <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
          <input
            type="text"
            placeholder="Buscar pedidos..."
            className="w-full rounded-lg border border-slate-300 py-2 pl-10 pr-4 text-sm focus:border-emerald-500 focus:outline-none"
          />
        </div>
        <button className="flex items-center gap-2 rounded-lg border border-slate-300 px-3 py-2 text-sm hover:bg-slate-50">
          <Filter className="h-4 w-4" />
          Filtros
        </button>
      </div>

      <div className="rounded-xl border bg-white shadow-sm">
        <table className="w-full">
          <thead>
            <tr className="border-b border-slate-200 text-left text-sm font-medium text-slate-500">
              <th className="px-6 py-4">Pedido</th>
              <th className="px-6 py-4">Cliente</th>
              <th className="px-6 py-4">Vendedor</th>
              <th className="px-6 py-4">Valor</th>
              <th className="px-6 py-4">Status</th>
              <th className="px-6 py-4">Ações</th>
            </tr>
          </thead>
          <tbody>
            {pedidos.map((pedido) => (
              <tr key={pedido.id} className="border-b border-slate-100 text-sm last:border-0 hover:bg-slate-50">
                <td className="px-6 py-4 font-medium text-slate-900">{pedido.id}</td>
                <td className="px-6 py-4 text-slate-600">{pedido.cliente}</td>
                <td className="px-6 py-4 text-slate-600">{pedido.vendedor}</td>
                <td className="px-6 py-4">R$ {pedido.valor.toLocaleString()}</td>
                <td className="px-6 py-4">
                  <span className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-medium ${statusColor[pedido.status]}`}>
                    {pedido.status}
                  </span>
                </td>
                <td className="px-6 py-4">
                  <button className="text-sm text-emerald-600 hover:text-emerald-800">Detalhes</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
