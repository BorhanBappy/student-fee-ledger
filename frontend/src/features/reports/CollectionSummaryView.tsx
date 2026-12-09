import { Loader, Table, Text } from '@mantine/core';
import { useCollectionSummary } from '../../api/reports';
import { AmountStrip } from '../../components/AmountStrip';
import { ErrorAlert } from '../../components/ErrorAlert';
import { Panel } from '../../components/Panel';
import { formatMonth, type DayRange } from '../../utils/collectionPeriod';
import { formatTaka } from '../../utils/money';

const dayFormat = new Intl.DateTimeFormat('en-GB', { day: '2-digit', month: 'short', year: 'numeric', timeZone: 'UTC' });

function formatDay(day: string): string {
  const [year, month, date] = day.split('-').map(Number);
  return dayFormat.format(new Date(Date.UTC(year, month - 1, date)));
}

function formatPeriod(key: string, unit: 'day' | 'month' | 'year'): string {
  return unit === 'day' ? formatDay(key) : unit === 'month' ? formatMonth(key) : key;
}

interface CollectionSummaryViewProps {
  /** Null for all branches. */
  branchId: string | null;
  range: DayRange | null;
  /** What each row of the list stands for. */
  by: 'day' | 'month' | 'year';
  /** What the range is, for example "December 2026". */
  label: string;
}

export function CollectionSummaryView({ branchId, range, by, label }: CollectionSummaryViewProps) {
  const summary = useCollectionSummary(branchId, range, by);
  const data = summary.data;

  return (
    <>
      {summary.isFetching && <Loader size="sm" />}
      <ErrorAlert error={summary.error} title="Cannot load the collection" />

      {data && (
        <>
          <Text c="dimmed">
            {branchId === null ? 'All branches' : data.branches[0]?.branchName}, {label}. Payments count on the day
            they were received; reversals on the day they were made.
          </Text>
          <AmountStrip
            amounts={[
              { label: 'Collected', value: data.totalCollected },
              { label: 'Reversed', value: data.totalReversed, color: 'var(--serial)' },
              { label: 'Net', value: data.net, color: 'var(--mantine-color-ink-8)' },
            ]}
          />

          {branchId === null && (
            <Panel title="By branch">
              <Table.ScrollContainer minWidth={520}>
                <Table>
                  <Table.Thead>
                    <Table.Tr>
                      <Table.Th>Branch</Table.Th>
                      <Table.Th ta="right">Collected</Table.Th>
                      <Table.Th ta="right">Reversed</Table.Th>
                      <Table.Th ta="right">Net</Table.Th>
                    </Table.Tr>
                  </Table.Thead>
                  <Table.Tbody>
                    {data.branches.map((b) => (
                      <Table.Tr key={b.branchId}>
                        <Table.Td>
                          {b.branchName} ({b.branchCode})
                        </Table.Td>
                        <Table.Td ta="right">{formatTaka(b.collected)}</Table.Td>
                        <Table.Td ta="right">{formatTaka(b.reversed)}</Table.Td>
                        <Table.Td ta="right">{formatTaka(b.net)}</Table.Td>
                      </Table.Tr>
                    ))}
                    <Table.Tr fw={700}>
                      <Table.Td>Total</Table.Td>
                      <Table.Td ta="right">{formatTaka(data.totalCollected)}</Table.Td>
                      <Table.Td ta="right">{formatTaka(data.totalReversed)}</Table.Td>
                      <Table.Td ta="right">{formatTaka(data.net)}</Table.Td>
                    </Table.Tr>
                  </Table.Tbody>
                </Table>
              </Table.ScrollContainer>
            </Panel>
          )}

          {(data.periods.length > 1 || data.periodUnit !== 'day') && (
            <Panel title={`By ${data.periodUnit}`}>
              <Table.ScrollContainer minWidth={520}>
                <Table>
                  <Table.Thead>
                    <Table.Tr>
                      <Table.Th ta="left" tt="capitalize">
                        {data.periodUnit}
                      </Table.Th>
                      <Table.Th ta="right">Collected</Table.Th>
                      <Table.Th ta="right">Reversed</Table.Th>
                      <Table.Th ta="right">Net</Table.Th>
                    </Table.Tr>
                  </Table.Thead>
                  <Table.Tbody>
                    {data.periods.map((p) => (
                      <Table.Tr key={p.key}>
                        <Table.Td>{formatPeriod(p.key, data.periodUnit)}</Table.Td>
                        <Table.Td ta="right">{formatTaka(p.collected)}</Table.Td>
                        <Table.Td ta="right">{formatTaka(p.reversed)}</Table.Td>
                        <Table.Td ta="right">{formatTaka(p.net)}</Table.Td>
                      </Table.Tr>
                    ))}
                  </Table.Tbody>
                </Table>
              </Table.ScrollContainer>
            </Panel>
          )}
        </>
      )}
    </>
  );
}
