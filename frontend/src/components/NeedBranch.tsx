import { Alert } from '@mantine/core';

export function NeedBranch({ action }: { action: string }) {
  return (
    <Alert color="yellow" title="No branch selected">
      Select your branch at the top of the page to {action}.
    </Alert>
  );
}
