import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Layout } from './components/layout/Layout';
import { Dashboard } from './pages/Dashboard';
import { Vendas } from './pages/Vendas';
import { Estoque } from './pages/Estoque';
import { Compras } from './pages/Compras';
import { Producao } from './pages/Producao';
import { Financeiro } from './pages/Financeiro';
import { Fiscal } from './pages/Fiscal';
import { Logistica } from './pages/Logistica';
import { RH } from './pages/RH';
import { Controladoria } from './pages/Controladoria';
import { Admin } from './pages/Admin';

const queryClient = new QueryClient();

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<Layout />}>
            <Route index element={<Dashboard />} />
            <Route path="vendas" element={<Vendas />} />
            <Route path="estoque" element={<Estoque />} />
            <Route path="compras" element={<Compras />} />
            <Route path="producao" element={<Producao />} />
            <Route path="financeiro" element={<Financeiro />} />
            <Route path="fiscal" element={<Fiscal />} />
            <Route path="logistica" element={<Logistica />} />
            <Route path="rh" element={<RH />} />
            <Route path="controladoria" element={<Controladoria />} />
            <Route path="centros-custo" element={<Controladoria />} />
            <Route path="relatorios" element={<Controladoria />} />
            <Route path="admin" element={<Admin />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}

export default App;
