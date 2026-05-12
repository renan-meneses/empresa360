import { Outlet } from 'react-router-dom';
import { Sidebar } from './Sidebar';

export function Layout() {
  return (
    <div className="flex h-screen bg-slate-50">
      <Sidebar />
      <main className="ml-64 flex-1 overflow-auto p-6">
        <Outlet />
      </main>
    </div>
  );
}
