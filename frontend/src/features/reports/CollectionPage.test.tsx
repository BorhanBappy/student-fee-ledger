import { screen, waitFor } from '@testing-library/react';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import type { CollectionReport } from '../../api/types';
import { mockApi, renderWithProviders, testBranch } from '../../test/render';
import { todayInDhaka } from '../../utils/dhakaTime';
import { CollectionPage } from './CollectionPage';

const report: CollectionReport = {
  branchId: testBranch.id,
  branchName: testBranch.name,
  date: '2026-12-08',
  totalCollected: 1500,
  totalReversed: 4000,
  net: -2500,
  payments: [
    {
      paymentId: 'payment-1',
      receiptNo: '0010000007',
      studentId: 'student-1',
      studentName: 'Rahim',
      amount: 1500,
      receivedAt: '2026-12-07T18:05:00Z',
    },
  ],
  reversals: [
    {
      reversalId: 'reversal-1',
      paymentId: 'payment-0',
      receiptNo: '0010000002',
      studentId: 'student-2',
      studentName: 'Karim',
      amount: 4000,
      reason: 'Wrong student',
      receivedAt: '2026-12-01T04:00:00Z',
      reversedAt: '2026-12-08T10:00:00Z',
    },
  ],
};

describe('CollectionPage', () => {
  let http: ReturnType<typeof mockApi>;

  beforeEach(() => {
    http = mockApi();
  });

  afterEach(() => http.restore());

  it("asks for today's Dhaka collection of the selected branch and shows it in Dhaka time", async () => {
    renderWithProviders(<CollectionPage />);

    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    const { config } = http.request(0);
    expect(config.url).toBe(`/branches/${testBranch.id}/collections`);
    expect(config.params).toEqual({ date: todayInDhaka() });

    http.respond(0, 200, report);

    expect(await screen.findByText('0010000007')).toBeInTheDocument();
    // 18:05 UTC on the 7th is 00:05 on the 8th in Dhaka.
    expect(screen.getByText('08 Dec 2026, 12:05 am')).toBeInTheDocument();
    expect(screen.getByText('Tk -2,500')).toBeInTheDocument();
    expect(screen.getByText('Wrong student')).toBeInTheDocument();
    expect(screen.getByText('08 Dec 2026, 4:00 pm')).toBeInTheDocument();
  });

  it('asks for a branch when none is selected', () => {
    renderWithProviders(<CollectionPage />, { branch: null });

    expect(screen.getByText('Select a branch to see its collection.')).toBeInTheDocument();
    expect(http.adapter).not.toHaveBeenCalled();
  });
});
