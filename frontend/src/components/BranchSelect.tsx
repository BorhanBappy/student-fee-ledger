import { Select } from '@mantine/core';
import { useBranches } from '../api/branches';
import { useSelectedBranch } from '../branch/useSelectedBranch';

export function BranchSelect() {
  const branches = useBranches();
  const { branch, setBranchId } = useSelectedBranch();

  const placeholder = branches.isPending
    ? 'Loading branches...'
    : branches.isError
      ? 'Branches unavailable'
      : branches.data.length === 0
        ? 'No branches yet'
        : 'Select a branch';

  return (
    <Select
      aria-label="Branch"
      placeholder={placeholder}
      data={(branches.data ?? []).map((b) => ({ value: b.id, label: `${b.name} (${b.code})` }))}
      value={branch?.id ?? null}
      onChange={setBranchId}
      disabled={!branches.data?.length}
      searchable
      w={{ base: 150, sm: 240 }}
    />
  );
}
