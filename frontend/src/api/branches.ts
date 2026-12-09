import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from './client';
import type { Branch } from './types';

const branchesKey = ['branches'];

export function useBranches() {
  return useQuery({
    queryKey: branchesKey,
    queryFn: async () => (await api.get<Branch[]>('/branches')).data,
  });
}

export interface CreateBranchInput {
  name: string;
  code?: string;
}

export function useCreateBranch() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (input: CreateBranchInput) => (await api.post<Branch>('/branches', input)).data,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: branchesKey }),
  });
}
