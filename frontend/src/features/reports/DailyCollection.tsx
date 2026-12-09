import { Anchor, Table, Text } from '@mantine/core';
import { Link } from 'react-router';
import { useCollection } from '../../api/reports';
import { AmountStrip } from '../../components/AmountStrip';
import { ErrorAlert } from '../../components/ErrorAlert';
import { Panel } from '../../components/Panel';
import { ReceiptNo } from '../../components/ReceiptNo';
import { formatDhakaDateTime } from '../../utils/dhakaTime';
import { formatTaka } from '../../utils/money';

/** One branch on one day, with every payment and reversal listed. */
export function DailyCollection({ branchId, date }: { branchId: string; date: string }) {
  const report = useCollection(branchId, date);

  return (
    <>
      <ErrorAlert error={report.error} title="Cannot load the collection" />

      {report.data && (
        <>
          <Text c="dimmed">
            {report.data.branchName}, {report.data.date}. Payments count on the day they were received; reversals on
            the day they were made.
          </Text>
          <AmountStrip
            amounts={[
              { label: 'Collected', value: report.data.totalCollected },
              { label: 'Reversed', value: report.data.totalReversed, color: 'var(--serial)' },
              { label: 'Net', value: report.data.net, color: 'var(--mantine-color-ink-8)' },
            ]}
          />

          <Panel title={`Payments (${report.data.payments.length})`}>
            {report.data.payments.length === 0 ? (
              <Text c="dimmed">No payments on this day.</Text>
            ) : (
              <Table.ScrollContainer minWidth={600}>
                <Table>
                  <Table.Thead>
                    <Table.Tr>
                      <Table.Th>Receipt no.</Table.Th>
                      <Table.Th>Received at</Table.Th>
                      <Table.Th>Student</Table.Th>
                      <Table.Th ta="right">Amount</Table.Th>
                    </Table.Tr>
                  </Table.Thead>
                  <Table.Tbody>
                    {report.data.payments.map((p) => (
                      <Table.Tr key={p.paymentId}>
                        <Table.Td>
                          <ReceiptNo value={p.receiptNo} />
                        </Table.Td>
                        <Table.Td>{formatDhakaDateTime(p.receivedAt)}</Table.Td>
                        <Table.Td>
                          <Anchor component={Link} to={`/students/${p.studentId}`}>
                            {p.studentName}
                          </Anchor>
                        </Table.Td>
                        <Table.Td ta="right">{formatTaka(p.amount)}</Table.Td>
                      </Table.Tr>
                    ))}
                  </Table.Tbody>
                </Table>
              </Table.ScrollContainer>
            )}
          </Panel>

          <Panel title={`Reversals (${report.data.reversals.length})`}>
            {report.data.reversals.length === 0 ? (
              <Text c="dimmed">No reversals on this day.</Text>
            ) : (
              <Table.ScrollContainer minWidth={760}>
                <Table>
                  <Table.Thead>
                    <Table.Tr>
                      <Table.Th>Receipt no.</Table.Th>
                      <Table.Th>Reversed at</Table.Th>
                      <Table.Th>Received at</Table.Th>
                      <Table.Th>Student</Table.Th>
                      <Table.Th>Reason</Table.Th>
                      <Table.Th ta="right">Amount</Table.Th>
                    </Table.Tr>
                  </Table.Thead>
                  <Table.Tbody>
                    {report.data.reversals.map((r) => (
                      <Table.Tr key={r.reversalId}>
                        <Table.Td>
                          <ReceiptNo value={r.receiptNo} />
                        </Table.Td>
                        <Table.Td>{formatDhakaDateTime(r.reversedAt)}</Table.Td>
                        <Table.Td>{formatDhakaDateTime(r.receivedAt)}</Table.Td>
                        <Table.Td>
                          <Anchor component={Link} to={`/students/${r.studentId}`}>
                            {r.studentName}
                          </Anchor>
                        </Table.Td>
                        <Table.Td>{r.reason}</Table.Td>
                        <Table.Td ta="right">{formatTaka(r.amount)}</Table.Td>
                      </Table.Tr>
                    ))}
                  </Table.Tbody>
                </Table>
              </Table.ScrollContainer>
            )}
          </Panel>
        </>
      )}
    </>
  );
}
