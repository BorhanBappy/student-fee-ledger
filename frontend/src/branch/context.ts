import { createContext } from 'react';

export interface SelectedBranchState {
  branchId: string | null;
  setBranchId: (id: string | null) => void;
}

export const SelectedBranchContext = createContext<SelectedBranchState | null>(null);
