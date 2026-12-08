import { useLocalStorage } from '@mantine/hooks';
import type { ReactNode } from 'react';
import { SelectedBranchContext } from './context';

/** Keeps the branch the cashier works at, and remembers it in localStorage. */
export function SelectedBranchProvider({ children }: { children: ReactNode }) {
  const [branchId, setBranchId] = useLocalStorage<string | null>({
    key: 'fee-ledger.branch-id',
    defaultValue: null,
    getInitialValueInEffect: false,
  });

  return <SelectedBranchContext value={{ branchId, setBranchId }}>{children}</SelectedBranchContext>;
}
