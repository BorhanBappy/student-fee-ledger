import { useContext } from 'react';
import { useBranches } from '../api/branches';
import { SelectedBranchContext } from './context';

/** The selected branch, or null when none is selected or the saved one no longer exists. */
export function useSelectedBranch() {
  const state = useContext(SelectedBranchContext);
  if (!state) {
    throw new Error('useSelectedBranch must be used inside SelectedBranchProvider.');
  }

  const branches = useBranches();
  const branch = branches.data?.find((b) => b.id === state.branchId) ?? null;

  return { branch, setBranchId: state.setBranchId };
}
