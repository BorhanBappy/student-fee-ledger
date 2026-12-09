import { useQuery } from '@tanstack/react-query';
import { api } from './client';
import type { CollectionReport, CollectionSummary, DueReport } from './types';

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

/** The collection of one branch, or of all branches when branchId is null, over a range of Dhaka days. */
export function useCollectionSummary(branchId: string | null, range: { from: string; to: string } | null,
  by: 'day' | 'month' | 'year',
) {
  return useQuery({
    queryKey: ['reports', 'collection-summary', branchId, range?.from, range?.to, by],
    queryFn: async () =>
      (await api.get<CollectionSummary>('/collections', { params: { ...range, by, branchId: branchId ?? undefined } })).data,
    enabled: !!range,
  });
}
