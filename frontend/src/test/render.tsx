import { MantineProvider } from '@mantine/core';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render } from '@testing-library/react';
import { AxiosError, type AxiosAdapter, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios';
import type { ReactElement } from 'react';
import { MemoryRouter } from 'react-router';
import { vi } from 'vitest';
import { api } from '../api/client';
import type { Branch } from '../api/types';
import { SelectedBranchProvider } from '../branch/SelectedBranchProvider';

export const testBranch: Branch = { id: 'branch-1', name: 'Dhanmondi', code: '001' };

/** Renders with every provider the app uses, and the given branch selected. */
export function renderWithProviders(ui: ReactElement, { branch = testBranch }: { branch?: Branch | null } = {}) {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false, staleTime: Infinity }, mutations: { retry: false } },
  });
  queryClient.setQueryData(['branches'], branch ? [branch] : []);
  localStorage.setItem('fee-ledger.branch-id', JSON.stringify(branch?.id ?? null));

  return render(
    <MantineProvider>
      <QueryClientProvider client={queryClient}>
        <SelectedBranchProvider>
          <MemoryRouter>{ui}</MemoryRouter>
        </SelectedBranchProvider>
      </QueryClientProvider>
    </MantineProvider>,
  );
}

/** Replaces the HTTP layer of the API client. Each request waits until the test answers it. */
export function mockApi() {
  const original = api.defaults.adapter;
  const pending: { config: InternalAxiosRequestConfig; resolve: (r: AxiosResponse) => void; reject: (e: unknown) => void }[] = [];

  const adapter = vi.fn<AxiosAdapter>(
    (config) => new Promise((resolve, reject) => pending.push({ config, resolve, reject })),
  );
  api.defaults.adapter = adapter;

  return {
    adapter,
    /** The request at this position, in the order they were sent. */
    request: (index: number) => pending[index],
    respond(index: number, status: number, data: unknown) {
      const { config, resolve, reject } = pending[index];
      const response = { data, status, statusText: String(status), headers: {}, config };
      if (status < 400) {
        resolve(response);
      } else {
        reject(new AxiosError(`HTTP ${status}`, AxiosError.ERR_BAD_REQUEST, config, null, response));
      }
    },
    /** Fails the request the way a stopped server does: no response at all. */
    failNetwork(index: number) {
      const { config, reject } = pending[index];
      reject(new AxiosError('Network Error', AxiosError.ERR_NETWORK, config));
    },
    restore: () => {
      api.defaults.adapter = original;
    },
  };
}
