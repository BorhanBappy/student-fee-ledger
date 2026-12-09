import { Select } from '@mantine/core';
import { useBranches } from '../../api/branches';

/** The value that stands for every branch, for a report that can add them up. */
export const ALL_BRANCHES = 'all';

interface ReportBranchSelectProps {
  value: string | null;
  onChange: (id: string | null) => void;
  allowAll?: boolean;
}

export function ReportBranchSelect({ value, onChange, allowAll }: ReportBranchSelectProps) {
  const branches = useBranches();

  return (
    <Select
      label="Branch"
      placeholder={branches.isPending ? 'Loading branches...' : 'Select a branch'}
      data={[
        ...(allowAll ? [{ value: ALL_BRANCHES, label: 'All branches' }] : []),
        ...(branches.data ?? []).map((b) => ({ value: b.id, label: `${b.name} (${b.code})` })),
      ]}
      value={value}
      onChange={onChange}
      searchable
      allowDeselect={false}
      w={260}
    />
  );
}
