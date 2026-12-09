import { fireEvent, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import type { Payment, StudentDetails } from '../../api/types';
import { mockApi, renderWithProviders, testBranch } from '../../test/render';
import { PaymentForm } from './PaymentForm';

const student: StudentDetails = {
  id: 'student-1',
  name: 'Rahim',
  mobile: '01712345678',
  branchId: testBranch.id,
  branchName: testBranch.name,
  programId: 'program-1',
  programName: 'Web Development',
  discountPercent: 0,
  totalFee: 10_000,
  totalDiscount: 0,
  totalPayable: 10_000,
  totalPaid: 0,
  due: 10_000,
  enrolledAt: '2026-12-08T04:00:00Z',
  courses: [],
  payments: [],
};

const payment = (receiptNo: string): Payment => ({
  id: `payment-${receiptNo}`,
  studentId: student.id,
  branchId: testBranch.id,
  branchName: testBranch.name,
  amount: 500,
  receiptNo,
  receivedAt: '2026-12-08T09:30:00Z',
  reversal: null,
});

describe('PaymentForm', () => {
  let http: ReturnType<typeof mockApi>;

  beforeEach(() => {
    http = mockApi();
  });

  afterEach(() => http.restore());

  async function enterAmount() {
    await userEvent.type(screen.getByLabelText(/Amount/), '500');
  }

  const submitButton = () => screen.getByRole('button', { name: 'Receive payment' });
  const keyOf = (index: number) => http.request(index).config.headers.get('Idempotency-Key');

  it('sends one request when the button is clicked twice', async () => {
    renderWithProviders(<PaymentForm student={student} />);
    await enterAmount();

    // Two clicks before React renders the button as disabled.
    fireEvent.click(submitButton());
    fireEvent.click(submitButton());

    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    expect(http.request(0).config.data).toBe(JSON.stringify({ branchId: testBranch.id, amount: 500 }));

    http.respond(0, 201, payment('0010000001'));
    expect(await screen.findByText('0010000001')).toBeInTheDocument();
    expect(http.adapter).toHaveBeenCalledTimes(1);
  });

  it('retries with the same key after a network error, and uses a new key after a success', async () => {
    renderWithProviders(<PaymentForm student={student} />);
    await enterAmount();

    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    http.failNetwork(0);
    expect(await screen.findByText(/Cannot reach the server/)).toBeInTheDocument();

    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(2));
    expect(keyOf(1)).toBe(keyOf(0));
    http.respond(1, 201, payment('0010000001'));
    expect(await screen.findByText('0010000001')).toBeInTheDocument();

    await enterAmount();
    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(3));
    expect(keyOf(2)).not.toBe(keyOf(0));
  });

  it('shows the server message and uses a new key after a rejected payment', async () => {
    renderWithProviders(<PaymentForm student={student} />);
    await enterAmount();

    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    http.respond(0, 422, { status: 422, title: 'The amount is more than the due of 100 taka.' });
    expect(await screen.findByText('The amount is more than the due of 100 taka.')).toBeInTheDocument();

    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(2));
    expect(keyOf(1)).not.toBe(keyOf(0));
  });

  it('cannot receive a payment without a branch', () => {
    renderWithProviders(<PaymentForm student={student} />, { branch: null });

    expect(screen.getByText('No branch selected')).toBeInTheDocument();
    expect(submitButton()).toBeDisabled();
  });

  it('sends an entered time as Dhaka time', async () => {
    renderWithProviders(<PaymentForm student={student} />);
    await enterAmount();
    fireEvent.change(screen.getByLabelText(/Received at/), { target: { value: '2026-12-08T15:30' } });

    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    expect(JSON.parse(http.request(0).config.data).receivedAt).toBe('2026-12-08T15:30:00+06:00');
  });

  it('shows a running Dhaka clock and lets the server stamp it when it is not changed', async () => {
    renderWithProviders(<PaymentForm student={student} />);

    const field = screen.getByLabelText(/Received at/) as HTMLInputElement;
    expect(field.value).toMatch(/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?$/);

    await enterAmount();
    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    expect(JSON.parse(http.request(0).config.data).receivedAt).toBeUndefined();
  });

  it('offers to print the receipt after a payment', async () => {
    renderWithProviders(<PaymentForm student={student} />);
    await enterAmount();
    fireEvent.click(submitButton());
    await waitFor(() => expect(http.adapter).toHaveBeenCalledTimes(1));
    http.respond(0, 201, payment('0010000009'));

    expect(await screen.findByRole('button', { name: /Print receipt/ })).toBeInTheDocument();
  });
});
