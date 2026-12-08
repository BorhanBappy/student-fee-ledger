import { QueryClient } from '@tanstack/react-query';
import { ApiError } from './client';

export function createQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: {
        // A 4xx answer will not change on retry. A network error or a 5xx might.
        retry: (failureCount, error) =>
          !(error instanceof ApiError && error.status !== undefined && error.status < 500) && failureCount < 2,
      },
      mutations: {
        // Never repeat a write on its own. The user decides, and a payment retry reuses its key.
        retry: false,
      },
    },
  });
}
