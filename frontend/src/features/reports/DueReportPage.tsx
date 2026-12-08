import { Alert, Card, Group, Loader, SimpleGrid, Stack, Table, Text, Title } from '@mantine/core';
import { useDues } from '../../api/reports';
import { AmountCard } from '../../components/AmountCard';
import { ErrorAlert } from '../../components/ErrorAlert';
import { formatTaka } from '../../utils/money';
import { ReportBranchSelect } from './ReportBranchSelect';
import { useReportBranch } from './useReportBranch';

export function DueReportPage() {
  const [branchId, setBranchId] = useReportBranch();
  const report = useDues(branchId);

  return (
    <Stack>
      <Title order={2}>Due report</Title>
      <Group align="flex-end">
        <ReportBranchSelect value={branchId} onChange={setBranchId} />
        {report.isFetching && <Loader size="sm" mb={8} />}
      </Group>

      {!branchId && <Alert color="yellow">Select a branch to see its dues.</Alert>}
      <ErrorAlert error={report.error} title="Cannot load the dues" />

      {report.data && (
        <>
          <Text c="dimmed">
            {report.data.studentCount} students admitted at {report.data.branchName}, wherever they paid.
          </Text>
          <SimpleGrid cols={{ base: 1, sm: 3 }}>
            <AmountCard label="Payable" value={report.data.totalPayable} />
            <AmountCard label="Paid" value={report.data.totalPaid} />
            <AmountCard label="Due" value={report.data.totalDue} color={report.data.totalDue > 0 ? 'red' : 'green'} />
          </SimpleGrid>

          <Card withBorder>
            {report.data.programs.length === 0 ? (
              <Text c="dimmed">No students are admitted at this branch.</Text>
            ) : (
              <Table striped>
                <Table.Thead>
                  <Table.Tr>
                    <Table.Th>Program</Table.Th>
                    <Table.Th ta="right">Students</Table.Th>
                    <Table.Th ta="right">Payable</Table.Th>
                    <Table.Th ta="right">Paid</Table.Th>
                    <Table.Th ta="right">Due</Table.Th>
                  </Table.Tr>
                </Table.Thead>
                <Table.Tbody>
                  {report.data.programs.map((p) => (
                    <Table.Tr key={p.programId}>
                      <Table.Td>{p.programName}</Table.Td>
                      <Table.Td ta="right">{p.studentCount}</Table.Td>
                      <Table.Td ta="right">{formatTaka(p.totalPayable)}</Table.Td>
                      <Table.Td ta="right">{formatTaka(p.totalPaid)}</Table.Td>
                      <Table.Td ta="right">{formatTaka(p.totalDue)}</Table.Td>
                    </Table.Tr>
                  ))}
                </Table.Tbody>
                <Table.Tfoot>
                  <Table.Tr fw={700}>
                    <Table.Td>Total</Table.Td>
                    <Table.Td ta="right">{report.data.studentCount}</Table.Td>
                    <Table.Td ta="right">{formatTaka(report.data.totalPayable)}</Table.Td>
                    <Table.Td ta="right">{formatTaka(report.data.totalPaid)}</Table.Td>
                    <Table.Td ta="right">{formatTaka(report.data.totalDue)}</Table.Td>
                  </Table.Tr>
                </Table.Tfoot>
              </Table>
            )}
          </Card>
        </>
      )}
    </Stack>
  );
}
