import { TrendingUp, TrendingDown, DollarSign, Package, ShoppingCart, AlertTriangle } from 'lucide-react';

const stats = [
  { label: 'Receita do Mês', value: 'R$ 485.000', change: '+12%', positive: true, icon: TrendingUp },
  { label: 'Despesas do Mês', value: 'R$ 312.000', change: '+5%', positive: false, icon: TrendingDown },
  { label: 'Lucro Estimado', value: 'R$ 173.000', change: '+18%', positive: true, icon: DollarSign },
  { label: 'Margem de Contribuição', value: '35,7%', change: '+2%', positive: true, icon: TrendingUp },
];

const alerts = [
  { label: 'Pedidos Pendentes', value: 12, icon: ShoppingCart, color: 'text-amber-600' },
  { label: 'OP em Atraso', value: 3, icon: Package, color: 'text-red-600' },
  { label: 'Contas Vencidas', value: 'R$ 8.500', icon: AlertTriangle, color: 'text-red-600' },
  { label: 'Produtos Abaixo do Mínimo', value: 7, icon: AlertTriangle, color: 'text-amber-600' },
];

export function Dashboard() {
  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Dashboard Executivo</h1>
        <p className="mt-1 text-sm text-slate-500">Visão consolidada da empresa em tempo real</p>
      </div>

      <div className="grid grid-cols-4 gap-4">
        {stats.map((stat) => (
          <div key={stat.label} className="rounded-xl border bg-white p-5 shadow-sm">
            <div className="flex items-center justify-between">
              <span className="text-sm font-medium text-slate-500">{stat.label}</span>
              <stat.icon className={`h-5 w-5 ${stat.positive ? 'text-emerald-500' : 'text-red-500'}`} />
            </div>
            <p className="mt-2 text-2xl font-bold text-slate-900">{stat.value}</p>
            <span className={`text-sm ${stat.positive ? 'text-emerald-600' : 'text-red-600'}`}>
              {stat.change} vs mês anterior
            </span>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-4 gap-4">
        {alerts.map((alert) => (
          <div key={alert.label} className="rounded-xl border bg-white p-5 shadow-sm">
            <div className="flex items-center justify-between">
              <span className="text-sm font-medium text-slate-500">{alert.label}</span>
              <alert.icon className={`h-5 w-5 ${alert.color}`} />
            </div>
            <p className={`mt-2 text-2xl font-bold ${alert.color}`}>{alert.value}</p>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-2 gap-6">
        <div className="rounded-xl border bg-white p-6 shadow-sm">
          <h3 className="font-semibold text-slate-900">Vendas por Vendedor</h3>
          <div className="mt-4 space-y-3">
            {[
              { name: 'Carlos Silva', value: 185000 },
              { name: 'Ana Oliveira', value: 142000 },
              { name: 'Marcos Santos', value: 98000 },
              { name: 'Julia Costa', value: 60000 },
            ].map((v) => (
              <div key={v.name}>
                <div className="flex justify-between text-sm">
                  <span>{v.name}</span>
                  <span className="font-medium">R$ {v.value.toLocaleString()}</span>
                </div>
                <div className="mt-1 h-2 rounded-full bg-slate-100">
                  <div
                    className="h-2 rounded-full bg-emerald-500"
                    style={{ width: `${(v.value / 185000) * 100}%` }}
                  />
                </div>
              </div>
            ))}
          </div>
        </div>

        <div className="rounded-xl border bg-white p-6 shadow-sm">
          <h3 className="font-semibold text-slate-900">Resultado por Centro de Custo</h3>
          <div className="mt-4 space-y-3">
            {[
              { name: 'Produção', value: 85000, color: 'text-emerald-600' },
              { name: 'Comercial', value: 42000, color: 'text-emerald-600' },
              { name: 'Administrativo', value: -12000, color: 'text-red-600' },
              { name: 'Logística', value: 18000, color: 'text-emerald-600' },
            ].map((c) => (
              <div key={c.name} className="flex justify-between text-sm">
                <span>{c.name}</span>
                <span className={`font-medium ${c.color}`}>
                  {c.value > 0 ? '+' : ''}R$ {Math.abs(c.value).toLocaleString()}
                </span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
