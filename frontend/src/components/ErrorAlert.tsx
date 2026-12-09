import { Alert } from '@mantine/core';
import { errorMessage } from '../api/client';

export function ErrorAlert({ error, title = 'Error' }: { error: unknown; title?: string }) {
  if (!error) {
    return null;
  }

  return (
    <Alert color="red" title={title} role="alert">
      {errorMessage(error)}
    </Alert>
  );
}
