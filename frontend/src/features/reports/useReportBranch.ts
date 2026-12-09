import { useState } from 'react';
import { useSelectedBranch } from '../../branch/useSelectedBranch';

/** A report can show any branch. It starts with the branch selected at the top of the page. */
export function useReportBranch() {
  const { branch } = useSelectedBranch();
  const [chosen, setChosen] = useState<string | null>(null);

  return [chosen ?? branch?.id ?? null, setChosen] as const;
}
