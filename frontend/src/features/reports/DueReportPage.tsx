import { Alert, Card, Group, Loader, Stack, Table, Text } from '@mantine/core';
import { useDues } from '../../api/reports';
import { AmountStrip } from '../../components/AmountStrip';
import { ErrorAlert } from '../../components/ErrorAlert';
import { PageHeader } from '../../components/PageHeader';
import { formatTaka } from '../../utils/money';
import { ReportBranchSelect } from './ReportBranchSelect';
import { useReportBranch } from './useReportBranch';

export function DueReportPage() {
  const [branchId, setBranchId] = useReportBranch();
  const report = useDues(branchId);

  return (
    <Stack gap="lg">
      <PageHeader title="Due report" description="What is still to be collected, by program." />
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
          <AmountStrip
            amounts={[
              { label: 'Payable', value: report.data.totalPayable },
              { label: 'Paid', value: report.data.totalPaid, color: 'var(--paid-ink)' },
              {
                label: 'Due',
                value: report.data.totalDue,
                color: report.data.totalDue > 0 ? 'var(--due-ink)' : 'var(--paid-ink)',
              },
            ]}
          />

          <Card>
            {report.data.programs.length === 0 ? (
              <Text c="dimmed">No students are admitted at this branch.</Text>
            ) : (
              <Table.ScrollContainer minWidth={560}>
              <Table>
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
              </Table.ScrollContainer>
            )}
          </Card>
        </>
      )}
    </Stack>
  );
}
