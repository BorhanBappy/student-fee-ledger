import { Alert, Anchor, Card, Group, Loader, SimpleGrid, Stack, Table, Text, TextInput, Title } from '@mantine/core';
import { useState } from 'react';
import { Link } from 'react-router';
import { useCollection } from '../../api/reports';
import { AmountCard } from '../../components/AmountCard';
import { ErrorAlert } from '../../components/ErrorAlert';
import { formatDhakaDateTime, todayInDhaka } from '../../utils/dhakaTime';
import { formatTaka } from '../../utils/money';
import { ReportBranchSelect } from './ReportBranchSelect';
import { useReportBranch } from './useReportBranch';

export function CollectionPage() {
  const [branchId, setBranchId] = useReportBranch();
  const [date, setDate] = useState(() => todayInDhaka());
  const report = useCollection(branchId, date);

  return (
    <Stack>
      <Title order={2}>Daily collection</Title>
      <Group align="flex-end">
        <ReportBranchSelect value={branchId} onChange={setBranchId} />
        <TextInput
          type="date"
          label="Date (Dhaka)"
          value={date}
          onChange={(e) => setDate(e.currentTarget.value)}
          max={todayInDhaka()}
          w={180}
        />
        {report.isFetching && <Loader size="sm" mb={8} />}
      </Group>

      {!branchId && <Alert color="yellow">Select a branch to see its collection.</Alert>}
      <ErrorAlert error={report.error} title="Cannot load the collection" />

      {report.data && (
        <>
          <Text c="dimmed">
            {report.data.branchName}, {report.data.date}. Payments count on the day they were received; reversals on
            the day they were made.
          </Text>
          <SimpleGrid cols={{ base: 1, sm: 3 }}>
            <AmountCard label="Collected" value={report.data.totalCollected} />
            <AmountCard label="Reversed" value={report.data.totalReversed} color="red" />
            <AmountCard label="Net" value={report.data.net} />
          </SimpleGrid>

          <Card withBorder>
            <Stack>
              <Title order={4}>Payments ({report.data.payments.length})</Title>
              {report.data.payments.length === 0 ? (
                <Text c="dimmed">No payments on this day.</Text>
              ) : (
                <Table striped>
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
                        <Table.Td ff="monospace">{p.receiptNo}</Table.Td>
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
              )}
            </Stack>
          </Card>

          <Card withBorder>
            <Stack>
              <Title order={4}>Reversals ({report.data.reversals.length})</Title>
              {report.data.reversals.length === 0 ? (
                <Text c="dimmed">No reversals on this day.</Text>
              ) : (
                <Table striped>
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
                        <Table.Td ff="monospace">{r.receiptNo}</Table.Td>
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
              )}
            </Stack>
          </Card>
        </>
      )}
    </Stack>
  );
}
