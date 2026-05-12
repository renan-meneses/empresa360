import api from './api';
import type { OrdemProducao } from '../types';

export const producaoService = {
  listar: () =>
    api.get<OrdemProducao[]>('/producao/ordens-producao'),

  criar: (data: Partial<OrdemProducao>) =>
    api.post('/producao/ordens-producao', data),

  liberar: (id: string) =>
    api.post(`/producao/ordens-producao/${id}/liberar`),

  concluir: (id: string) =>
    api.post(`/producao/ordens-producao/${id}/concluir`),
};
