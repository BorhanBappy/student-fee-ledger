import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useRef } from 'react';
import { useSingleFlight } from '../hooks/useSingleFlight';
import { randomId } from '../utils/randomId';
import { api, ApiError } from './client';
import { studentsKey } from './students';
import type { Payment, Reversal } from './types';

export interface ReceivePaymentInput {
  branchId: string;
  amount: number | null;
  /** ISO time with offset. Leave out for "now". */
  receivedAt?: string;
}

/**
 * Receives a payment with an Idempotency-Key, so a retry can never save it twice.
 *
 * The key changes after a success, and after a 4xx answer, because then nothing was saved.
 * After a network error, a timeout or a 5xx the payment may have been saved, so the next
 * attempt sends the same key and the server returns the saved payment instead of a second one.
 */
export function useReceivePayment(studentId: string) {
  const queryClient = useQueryClient();
  const key = useRef(randomId());
  const singleFlight = useSingleFlight();

  const mutation = useMutation({
    mutationFn: async ({ input, idempotencyKey }: { input: ReceivePaymentInput; idempotencyKey: string }) =>
      (
        await api.post<Payment>(`/students/${studentId}/payments`, input, {
          headers: { 'Idempotency-Key': idempotencyKey },
        })
      ).data,
    // Refresh after a failure too: a request that timed out may still have been saved.
    onSettled: () => queryClient.invalidateQueries({ queryKey: studentsKey }),
  });

  /** Resolves to the payment, or to undefined when it failed or another attempt is running. */
  const receive = (input: ReceivePaymentInput) =>
    singleFlight(async () => {
      try {
        const payment = await mutation.mutateAsync({ input, idempotencyKey: key.current });
        key.current = randomId();
        return payment;
      } catch (error) {
        if (error instanceof ApiError && error.status !== undefined && error.status < 500) {
          key.current = randomId();
        }
        return undefined;
      }
    });

  return { receive, isPending: mutation.isPending, error: mutation.error, reset: mutation.reset };
}

export function useReversePayment() {
  const queryClient = useQueryClient();
  const singleFlight = useSingleFlight();

  const mutation = useMutation({
    mutationFn: async ({ paymentId, reason }: { paymentId: string; reason: string }) =>
      (await api.post<Reversal>(`/payments/${paymentId}/reversal`, { reason })).data,
    onSettled: () => queryClient.invalidateQueries({ queryKey: studentsKey }),
  });

  /** Resolves to the reversal, or to undefined when it failed or another attempt is running. */
  const reverse = (paymentId: string, reason: string) =>
    singleFlight(() => mutation.mutateAsync({ paymentId, reason }).catch(() => undefined));

  return { reverse, isPending: mutation.isPending, error: mutation.error, reset: mutation.reset };
}
