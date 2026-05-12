import { NavLink } from 'react-router-dom';
import {
  LayoutDashboard, Users, Package, ShoppingCart, Truck,
  Factory, Wallet, FileText, BarChart3, Settings, UserCircle,
  ClipboardList, Building2,
} from 'lucide-react';

const menuItems = [
  { to: '/', icon: LayoutDashboard, label: 'Dashboard' },
  { to: '/vendas', icon: ShoppingCart, label: 'Vendas & CRM' },
  { to: '/estoque', icon: Package, label: 'Estoque' },
  { to: '/compras', icon: ClipboardList, label: 'Compras' },
  { to: '/producao', icon: Factory, label: 'Produção / PCP' },
  { to: '/financeiro', icon: Wallet, label: 'Financeiro' },
  { to: '/fiscal', icon: FileText, label: 'Fiscal' },
  { to: '/logistica', icon: Truck, label: 'Logística' },
  { to: '/rh', icon: Users, label: 'RH & DP' },
  { to: '/controladoria', icon: BarChart3, label: 'Controladoria' },
  { to: '/centros-custo', icon: Building2, label: 'Centros de Custo' },
  { to: '/relatorios', icon: BarChart3, label: 'Relatórios' },
  { to: '/admin', icon: Settings, label: 'Administração' },
];

export function Sidebar() {
  return (
    <aside className="fixed left-0 top-0 z-40 h-screen w-64 bg-slate-900 text-white">
      <div className="flex items-center gap-2 border-b border-slate-700 px-6 py-5">
        <BarChart3 className="h-7 w-7 text-emerald-400" />
        <span className="text-lg font-bold">Empresa 360</span>
      </div>

      <nav className="mt-4 space-y-1 px-3">
        {menuItems.map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            end={item.to === '/'}
            className={({ isActive }) =>
              `flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors ${
                isActive
                  ? 'bg-emerald-600 text-white'
                  : 'text-slate-300 hover:bg-slate-800 hover:text-white'
              }`
            }
          >
            <item.icon className="h-5 w-5" />
            {item.label}
          </NavLink>
        ))}
      </nav>

      <div className="absolute bottom-0 left-0 right-0 border-t border-slate-700 p-4">
        <div className="flex items-center gap-3">
          <UserCircle className="h-8 w-8 text-slate-400" />
          <div className="text-sm">
            <p className="font-medium">Admin</p>
            <p className="text-slate-400">admin@empresa360.com</p>
          </div>
        </div>
      </div>
    </aside>
  );
}
