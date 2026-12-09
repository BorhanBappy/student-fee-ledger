import { AppShell, Group, Menu, Text, Title } from '@mantine/core';
import { Link, NavLink, Outlet, useLocation } from 'react-router';
import { useSelectedBranch } from '../branch/useSelectedBranch';
import { BranchSelect } from './BranchSelect';

const links = [
  { to: '/students', label: 'Students' },
  { to: '/payments', label: 'Payment' },
  { to: '/reports/collection', label: 'Collection' },
  { to: '/reports/dues', label: 'Dues' },
];

const setupLinks = [
  { to: '/setup/branches', label: 'Branches' },
  { to: '/setup/programs', label: 'Programs' },
  { to: '/setup/courses', label: 'Courses and fees' },
];

export function Layout() {
  const { branch } = useSelectedBranch();
  const { pathname } = useLocation();
  const inSetup = pathname.startsWith('/setup');

  return (
    <AppShell header={{ height: { base: 112, md: 64 } }} padding={{ base: 'md', sm: 'xl' }}>
      <AppShell.Header px="md" className="app-header">
        <div className="header-row">
          <Title order={3}>Fee Ledger</Title>
          <nav className="header-nav">
            {links.map((link) => (
              <NavLink
                key={link.to}
                to={link.to}
                className={({ isActive }) =>
                  // Admission is part of the student screens, so it keeps "Students" lit.
                  isActive || (link.to === '/students' && pathname === '/admission') ? 'nav-link active' : 'nav-link'
                }
              >
                {link.label}
              </NavLink>
            ))}
            <Menu position="bottom-start" withinPortal>
              <Menu.Target>
                <button type="button" className={inSetup ? 'nav-link active' : 'nav-link'}>
                  Setup ▾
                </button>
              </Menu.Target>
              <Menu.Dropdown>
                {setupLinks.map((link) => (
                  <Menu.Item key={link.to} component={Link} to={link.to}>
                    {link.label}
                  </Menu.Item>
                ))}
              </Menu.Dropdown>
            </Menu>
          </nav>
          <Group gap="xs" wrap="nowrap" className={branch ? 'header-branch' : 'header-branch branch-missing'}>
            <Text size="sm" visibleFrom="lg">
              Your branch
            </Text>
            <BranchSelect />
          </Group>
        </div>
      </AppShell.Header>

      <AppShell.Main>
        <Outlet />
      </AppShell.Main>
    </AppShell>
  );
}
