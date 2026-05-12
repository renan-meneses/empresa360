import api from './api';
import type { PedidoVenda } from '../types';

export const vendasService = {
  listar: (params?: { status?: string }) =>
    api.get<PedidoVenda[]>('/vendas', { params }),

  obter: (id: string) =>
    api.get<PedidoVenda>(`/vendas/${id}`),

  criar: (data: Partial<PedidoVenda>) =>
    api.post('/vendas', data),

  aprovar: (id: string, aprovadorId: string) =>
    api.post(`/vendas/${id}/aprovar`, { pedidoId: id, aprovadorId }),

  cancelar: (id: string, motivo: string) =>
    api.post(`/vendas/${id}/cancelar`, { id, motivo }),
};
