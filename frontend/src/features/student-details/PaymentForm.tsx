import { Alert, Button, Card, CloseButton, Group, NumberInput, Stack, Text, TextInput, Title } from '@mantine/core';
import { useEffect, useState, type FormEvent } from 'react';
import { useReceivePayment } from '../../api/payments';
import type { Payment, StudentDetails } from '../../api/types';
import { useSelectedBranch } from '../../branch/useSelectedBranch';
import { ErrorAlert } from '../../components/ErrorAlert';
import { NeedBranch } from '../../components/NeedBranch';
import { PrintReceiptButton } from '../../components/PrintReceiptButton';
import { ReceiptNo } from '../../components/ReceiptNo';
import { dhakaLocalToIso, nowInDhakaLocalWithSeconds } from '../../utils/dhakaTime';
import { formatTaka } from '../../utils/money';
import { toNumberOrNull } from '../../utils/numberInput';

export function PaymentForm({ student }: { student: StudentDetails }) {
  const { branch } = useSelectedBranch();
  const payment = useReceivePayment(student.id);
  const [amount, setAmount] = useState<number | string>('');
  // Until the cashier changes it, the field is a clock that ticks every second. The payment then gets the time
  // of the moment it is saved, stamped by the server. A time typed by the cashier stops the clock and is used.
  const [edited, setEdited] = useState<string | null>(null);
  const [now, setNow] = useState(() => nowInDhakaLocalWithSeconds());
  const [lastPayment, setLastPayment] = useState<Payment | null>(null);

  useEffect(() => {
    const timer = window.setInterval(() => setNow(nowInDhakaLocalWithSeconds()), 1000);
    return () => window.clearInterval(timer);
  }, []);

  async function submit(event: FormEvent) {
    event.preventDefault();
    if (!branch) {
      return;
    }

    const saved = await payment.receive({
      branchId: branch.id,
      amount: toNumberOrNull(amount),
      receivedAt: edited ? dhakaLocalToIso(edited) : undefined,
    });

    if (saved) {
      setLastPayment(saved);
      setAmount('');
      setEdited(null);
    }
  }

  return (
    <Card>
      <form onSubmit={submit}>
        <Stack>
          <Title order={4}>Receive payment</Title>
          {!branch && <NeedBranch action="receive a payment" />}

          {lastPayment && (
            <div className="stub" role="status">
              <Group justify="space-between" wrap="nowrap">
                <Text fw={700} c="var(--paid-ink)">
                  Payment received
                </Text>
                <CloseButton aria-label="Dismiss" onClick={() => setLastPayment(null)} />
              </Group>
              <Text size="sm">
                Receipt no. <ReceiptNo value={lastPayment.receiptNo} />
              </Text>
              <Text fw={700} fz={24}>
                {formatTaka(lastPayment.amount)}
              </Text>
              <PrintReceiptButton student={student} payment={lastPayment} mt="sm" />
            </div>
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
                description="Running clock: the payment gets the time you press the button. Change it only to record an earlier payment."
                step={1}
                value={edited ?? now}
                onChange={(e) => setEdited(e.currentTarget.value || null)}
                max={now}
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
