import { Badge, Button, Group, Modal, Stack, Table, Text, Textarea } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState, type FormEvent } from 'react';
import { useReversePayment } from '../../api/payments';
import type { Payment, StudentDetails } from '../../api/types';
import { ErrorAlert } from '../../components/ErrorAlert';
import { Panel } from '../../components/Panel';
import { PrintReceiptButton } from '../../components/PrintReceiptButton';
import { ReceiptNo } from '../../components/ReceiptNo';
import { formatDhakaDateTime } from '../../utils/dhakaTime';
import { formatTaka } from '../../utils/money';

export function PaymentTable({ student, payments }: { student: StudentDetails; payments: Payment[] }) {
  const [reversing, setReversing] = useState<Payment | null>(null);

  return (
    <Panel title="Payments">
        {payments.length === 0 ? (
          <Text c="dimmed">No payments yet.</Text>
        ) : (
          <Table.ScrollContainer minWidth={720}>
          <Table>
            <Table.Thead>
              <Table.Tr>
                <Table.Th>Receipt no.</Table.Th>
                <Table.Th>Received at</Table.Th>
                <Table.Th>Branch</Table.Th>
                <Table.Th ta="right">Amount</Table.Th>
                <Table.Th>Status</Table.Th>
                <Table.Th />
              </Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {payments.map((p) => (
                <Table.Tr key={p.id} c={p.reversal ? 'dimmed' : undefined}>
                  <Table.Td>
                    <ReceiptNo value={p.receiptNo} />
                  </Table.Td>
                  <Table.Td>{formatDhakaDateTime(p.receivedAt)}</Table.Td>
                  <Table.Td>{p.branchName}</Table.Td>
                  <Table.Td ta="right" td={p.reversal ? 'line-through' : undefined}>
                    {formatTaka(p.amount)}
                  </Table.Td>
                  <Table.Td>
                    {p.reversal ? (
                      <Stack gap={0}>
                        <Badge color="gray" variant="light">
                          Reversed
                        </Badge>
                        <Text size="xs">
                          {formatDhakaDateTime(p.reversal.reversedAt)}: {p.reversal.reason}
                        </Text>
                      </Stack>
                    ) : (
                      <Badge color="green" variant="light">
                        Received
                      </Badge>
                    )}
                  </Table.Td>
                  <Table.Td>
                    {!p.reversal && (
                      <Group gap="xs" wrap="nowrap" justify="flex-end">
                        <PrintReceiptButton student={student} payment={p} size="xs" variant="subtle" />
                        <Button size="xs" variant="subtle" color="red" onClick={() => setReversing(p)}>
                          Reverse
                        </Button>
                      </Group>
                    )}
                  </Table.Td>
                </Table.Tr>
              ))}
            </Table.Tbody>
          </Table>
          </Table.ScrollContainer>
        )}

      {reversing && <ReverseModal payment={reversing} onClose={() => setReversing(null)} />}
    </Panel>
  );
}

function ReverseModal({ payment, onClose }: { payment: Payment; onClose: () => void }) {
  const reversal = useReversePayment();
  const [reason, setReason] = useState('');

  async function submit(event: FormEvent) {
    event.preventDefault();
    const saved = await reversal.reverse(payment.id, reason);
    if (saved) {
      notifications.show({ color: 'green', message: `Receipt ${payment.receiptNo} is reversed.` });
      onClose();
    }
  }

  return (
    <Modal opened onClose={onClose} title={`Reverse receipt ${payment.receiptNo}`} closeOnClickOutside={!reversal.isPending}>
      <form onSubmit={submit}>
        <Stack>
          <Text size="sm">
            The payment of {formatTaka(payment.amount)} stays in the history, but no longer counts as paid. This
            cannot be undone.
          </Text>
          <Textarea
            label="Reason"
            value={reason}
            onChange={(e) => setReason(e.currentTarget.value)}
            required
            autosize
            minRows={2}
            data-autofocus
          />
          <ErrorAlert error={reversal.error} title="The payment was not reversed" />
          <Group justify="flex-end">
            <Button variant="default" onClick={onClose} disabled={reversal.isPending}>
              Cancel
            </Button>
            <Button type="submit" color="red" loading={reversal.isPending}>
              Reverse payment
            </Button>
          </Group>
        </Stack>
      </form>
    </Modal>
  );
}
