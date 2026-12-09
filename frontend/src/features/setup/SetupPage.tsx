import { Stack } from '@mantine/core';
import { Outlet } from 'react-router';

export function SetupPage() {
  return (
    <Stack maw={880} mx="auto" gap="lg">
      <Outlet />
    </Stack>
  );
}
