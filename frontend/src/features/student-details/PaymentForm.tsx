import { Alert, Button, Card, Group, NumberInput, Stack, TextInput, Title } from '@mantine/core';
import { useState, type FormEvent } from 'react';
import { useReceivePayment } from '../../api/payments';
import type { Payment, StudentDetails } from '../../api/types';
import { useSelectedBranch } from '../../branch/useSelectedBranch';
import { ErrorAlert } from '../../components/ErrorAlert';
import { NeedBranch } from '../../components/NeedBranch';
import { dhakaLocalToIso, nowInDhakaLocal } from '../../utils/dhakaTime';
import { formatTaka } from '../../utils/money';
import { toNumberOrNull } from '../../utils/numberInput';

export function PaymentForm({ student }: { student: StudentDetails }) {
  const { branch } = useSelectedBranch();
  const payment = useReceivePayment(student.id);
  const [amount, setAmount] = useState<number | string>('');
  const [receivedAt, setReceivedAt] = useState('');
  const [lastPayment, setLastPayment] = useState<Payment | null>(null);

  async function submit(event: FormEvent) {
    event.preventDefault();
    if (!branch) {
      return;
    }

    const saved = await payment.receive({
      branchId: branch.id,
      amount: toNumberOrNull(amount),
      receivedAt: receivedAt ? dhakaLocalToIso(receivedAt) : undefined,
    });

    if (saved) {
      setLastPayment(saved);
      setAmount('');
      setReceivedAt('');
    }
  }

  return (
    <Card withBorder>
      <form onSubmit={submit}>
        <Stack>
          <Title order={4}>Receive payment</Title>
          {!branch && <NeedBranch action="receive a payment" />}

          {lastPayment && (
            <Alert color="green" title="Payment received" withCloseButton onClose={() => setLastPayment(null)}>
              Receipt no. <b>{lastPayment.receiptNo}</b>: {formatTaka(lastPayment.amount)}
            </Alert>
          )}

          {student.due === 0 ? (
            <Alert color="green">Nothing is due.</Alert>
          ) : (
            <>
              <Group align="flex-end">
                <NumberInput
                  label="Amount (Tk)"
                  value={amount}
                  onChange={setAmount}
                  min={1}
                  max={student.due}
                  allowNegative={false}
                  allowDecimal={false}
                  thousandSeparator=","
                  required
                  style={{ flex: 1 }}
                />
                <Button variant="default" onClick={() => setAmount(student.due)}>
                  Full due
                </Button>
              </Group>
              <TextInput
                type="datetime-local"
                label="Received at (Dhaka time)"
                description="Leave empty for now."
                value={receivedAt}
                onChange={(e) => setReceivedAt(e.currentTarget.value)}
                max={nowInDhakaLocal()}
              />
              <Button type="submit" loading={payment.isPending} disabled={!branch}>
                Receive payment
              </Button>
            </>
          )}

          <ErrorAlert error={payment.error} title="The payment was not received" />
        </Stack>
      </form>
    </Card>
  );
}
