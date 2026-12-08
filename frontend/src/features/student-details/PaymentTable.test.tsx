import { screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { renderWithProviders, testBranch } from '../../test/render';
import { PaymentTable } from './PaymentTable';

describe('PaymentTable', () => {
  it('shows times in Dhaka time while the browser is in another time zone', () => {
    renderWithProviders(
      <PaymentTable
        payments={[
          {
            id: 'payment-1',
            studentId: 'student-1',
            branchId: testBranch.id,
            branchName: testBranch.name,
            amount: 500,
            receiptNo: '0010000001',
            receivedAt: '2026-12-08T18:30:00Z',
            reversal: {
              id: 'reversal-1',
              paymentId: 'payment-1',
              reason: 'Wrong student',
              reversedAt: '2026-12-09T03:00:00Z',
            },
          },
        ]}
      />,
    );

    // 18:30 UTC is 00:30 the next day in Dhaka, but 13:30 the same day in New York.
    expect(screen.getByText('09 Dec 2026, 12:30 am')).toBeInTheDocument();
    expect(screen.getByText('09 Dec 2026, 9:00 am: Wrong student')).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Reverse' })).not.toBeInTheDocument();
  });
});
