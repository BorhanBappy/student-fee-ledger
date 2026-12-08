import { Alert, Button, Container, Stack } from '@mantine/core';
import { Link, useRouteError } from 'react-router';

/** Shown instead of a blank page when a screen fails to render. */
export function RouteError() {
  const error = useRouteError();

  return (
    <Container py="xl">
      <Stack align="flex-start">
        <Alert color="red" title="This screen stopped working">
          {error instanceof Error ? error.message : 'An unexpected error happened.'}
        </Alert>
        <Button onClick={() => window.location.reload()} variant="light">
          Reload the page
        </Button>
      </Stack>
    </Container>
  );
}

export function NotFound() {
  return (
    <Container py="xl">
      <Stack align="flex-start">
        <Alert color="yellow" title="Page not found">
          There is no page at this address.
        </Alert>
        <Button component={Link} to="/students" variant="light">
          Go to students
        </Button>
      </Stack>
    </Container>
  );
}
