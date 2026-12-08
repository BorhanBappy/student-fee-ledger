import { useQuery } from '@tanstack/react-query';
import { api } from './client';
import type { CollectionReport, DueReport } from './types';

const isDate = (value: string) => /^\d{4}-\d{2}-\d{2}$/.test(value);

export function useCollection(branchId: string | null, date: string) {
  return useQuery({
    queryKey: ['reports', 'collection', branchId, date],
    queryFn: async () =>
      (await api.get<CollectionReport>(`/branches/${branchId}/collections`, { params: { date } })).data,
    enabled: !!branchId && isDate(date),
  });
}

export function useDues(branchId: string | null) {
  return useQuery({
    queryKey: ['reports', 'dues', branchId],
    queryFn: async () => (await api.get<DueReport>(`/branches/${branchId}/dues`)).data,
    enabled: !!branchId,
  });
}
