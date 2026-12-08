import { Select } from '@mantine/core';
import { useBranches } from '../../api/branches';

export function ReportBranchSelect({ value, onChange }: { value: string | null; onChange: (id: string | null) => void }) {
  const branches = useBranches();

  return (
    <Select
      label="Branch"
      placeholder={branches.isPending ? 'Loading branches...' : 'Select a branch'}
      data={(branches.data ?? []).map((b) => ({ value: b.id, label: `${b.name} (${b.code})` }))}
      value={value}
      onChange={onChange}
      searchable
      allowDeselect={false}
      w={260}
    />
  );
}
