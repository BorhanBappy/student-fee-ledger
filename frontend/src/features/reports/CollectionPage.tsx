import { Alert, Group, NumberInput, Select, Stack, TextInput } from '@mantine/core';
import { useState } from 'react';
import { PageHeader } from '../../components/PageHeader';
import {
  formatMonth,
  periodRange,
  type PeriodInput,
  type PeriodMode,
} from '../../utils/collectionPeriod';
import { todayInDhaka } from '../../utils/dhakaTime';
import { CollectionSummaryView } from './CollectionSummaryView';
import { DailyCollection } from './DailyCollection';
import { ALL_BRANCHES, ReportBranchSelect } from './ReportBranchSelect';
import { useReportBranch } from './useReportBranch';

const periods: { value: PeriodMode; label: string }[] = [
  { value: 'day', label: 'Daily' },
  { value: 'month', label: 'Monthly' },
  { value: 'year', label: 'Yearly' },
];

export function CollectionPage() {
  const [branchId, setBranchId] = useReportBranch();
  const today = todayInDhaka();
  const thisMonth = today.slice(0, 7);
  const thisYear = Number(today.slice(0, 4));

  const [input, setInput] = useState<PeriodInput>({
    mode: 'day',
    fromDate: today,
    toDate: today,
    fromMonth: thisMonth,
    toMonth: thisMonth,
    fromYear: thisYear,
    toYear: thisYear,
  });
  const change = (part: Partial<PeriodInput>) => setInput((current) => ({ ...current, ...part }));

  const range = periodRange(input);
  const allBranches = branchId === ALL_BRANCHES;
  // A single day of a single branch lists every payment and reversal.
  const oneDay = input.mode === 'day' && range?.from === range?.to;

  return (
    <Stack gap="lg">
      <PageHeader title="Collection" description="Match the cash by day, month, year or any range of dates." />
      <Group align="flex-end">
        <ReportBranchSelect value={branchId} onChange={setBranchId} allowAll />
        <Select
          label="Period"
          data={periods}
          value={input.mode}
          onChange={(mode) => mode && change({ mode: mode as PeriodMode })}
          allowDeselect={false}
          w={160}
        />

        {input.mode === 'day' && (
          <>
            <TextInput
              type="date"
              label="From date"
              value={input.fromDate}
              onChange={(e) => change({ fromDate: e.currentTarget.value })}
              max={today}
              w={180}
            />
            <TextInput
              type="date"
              label="To date"
              value={input.toDate}
              onChange={(e) => change({ toDate: e.currentTarget.value })}
              max={today}
              w={180}
            />
          </>
        )}
        {input.mode === 'month' && (
          <>
            <TextInput
              type="month"
              label="From month"
              value={input.fromMonth}
              onChange={(e) => change({ fromMonth: e.currentTarget.value })}
              max={thisMonth}
              w={180}
            />
            <TextInput
              type="month"
              label="To month"
              value={input.toMonth}
              onChange={(e) => change({ toMonth: e.currentTarget.value })}
              max={thisMonth}
              w={180}
            />
          </>
        )}
        {input.mode === 'year' && (
          <>
            <NumberInput
              label="From year"
              value={input.fromYear}
              onChange={(fromYear) => change({ fromYear })}
              min={2000}
              max={thisYear}
              allowDecimal={false}
              allowNegative={false}
              w={120}
            />
            <NumberInput
              label="To year"
              value={input.toYear}
              onChange={(toYear) => change({ toYear })}
              min={2000}
              max={thisYear}
              allowDecimal={false}
              allowNegative={false}
              w={120}
            />
          </>
        )}
      </Group>

      {!branchId && <Alert color="yellow">Select a branch to see its collection.</Alert>}
      {!range && <Alert color="yellow">{backwards(input) ? 'The first one cannot be after the last one.' : 'Fill in both fields.'}</Alert>}

      {branchId && range && oneDay && !allBranches && <DailyCollection branchId={branchId} date={range.from} />}
      {branchId && range && !(oneDay && !allBranches) && (
        <CollectionSummaryView
          branchId={allBranches ? null : branchId}
          range={range}
          by={input.mode}
          label={describe(input)}
        />
      )}
    </Stack>
  );
}

function describe(input: PeriodInput): string {
  const pair = (first: string, last: string) => (first === last ? first : `${first} to ${last}`);
  switch (input.mode) {
    case 'day':
      return pair(input.fromDate, input.toDate);
    case 'month':
      return pair(formatMonth(input.fromMonth), formatMonth(input.toMonth));
    case 'year':
      return pair(String(input.fromYear), String(input.toYear));
  }
}

/** True when both ends are filled in but the first is after the last. */
function backwards(input: PeriodInput): boolean {
  switch (input.mode) {
    case 'day':
      return !!input.fromDate && !!input.toDate && input.fromDate > input.toDate;
    case 'month':
      return !!input.fromMonth && !!input.toMonth && input.fromMonth > input.toMonth;
    case 'year':
      return input.fromYear !== '' && input.toYear !== '' && Number(input.fromYear) > Number(input.toYear);
  }
}
