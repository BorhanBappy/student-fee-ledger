import { AppShell, Button, Group, Title } from '@mantine/core';
import { NavLink, Outlet } from 'react-router';
import { BranchSelect } from './BranchSelect';

const links = [
  { to: '/students', label: 'Students' },
  { to: '/admission', label: 'Admission' },
  { to: '/reports/collection', label: 'Collection' },
  { to: '/reports/dues', label: 'Dues' },
  { to: '/setup', label: 'Setup' },
];

export function Layout() {
  return (
    <AppShell header={{ height: 64 }} padding="md">
      <AppShell.Header px="md">
        <Group h="100%" justify="space-between" wrap="nowrap">
          <Group gap="lg" wrap="nowrap">
            <Title order={3}>Fee Ledger</Title>
            <Group gap={4} component="nav" wrap="nowrap">
              {links.map((link) => (
                <NavLink key={link.to} to={link.to} style={{ textDecoration: 'none' }}>
                  {({ isActive }) => (
                    <Button component="span" variant={isActive ? 'light' : 'subtle'}>
                      {link.label}
                    </Button>
                  )}
                </NavLink>
              ))}
            </Group>
          </Group>
          <BranchSelect />
        </Group>
      </AppShell.Header>

      <AppShell.Main>
        <Outlet />
      </AppShell.Main>
    </AppShell>
  );
}
