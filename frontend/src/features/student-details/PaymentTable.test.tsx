import { screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { renderWithProviders, testBranch } from '../../test/render';
import type { StudentDetails } from '../../api/types';
import { PaymentTable } from './PaymentTable';

const student: StudentDetails = {
  id: 'student-1',
  name: 'Rahim',
  mobile: '01712345678',
  branchId: testBranch.id,
  branchName: testBranch.name,
  programId: 'program-1',
  programName: 'Web Development',
  discountPercent: 0,
  totalFee: 1000,
  totalDiscount: 0,
  totalPayable: 1000,
  totalPaid: 0,
  due: 1000,
  enrolledAt: '2026-12-08T04:00:00Z',
  courses: [],
  payments: [],
};

describe('PaymentTable', () => {
  it('shows times in Dhaka time while the browser is in another time zone', () => {
    renderWithProviders(
      <PaymentTable
        student={student}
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
