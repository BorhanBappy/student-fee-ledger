import { Alert, Button, Group, Text } from '@mantine/core';
import { Link } from 'react-router';
import { useBranches } from '../../api/branches';
import { PageHeader } from '../../components/PageHeader';
import { usePrograms } from '../../api/programs';
import { BranchSection } from './BranchSection';

export function BranchesTab() {
  const branches = useBranches();
  const programs = usePrograms();
  const needsProgram = !!branches.data?.length && programs.data?.length === 0;

  return (
    <>
      <PageHeader title="Branches" description="Add a branch. Its 3-digit code starts every receipt number." />
      {needsProgram && (
        <Alert color="blue" title="Next: add a program">
          <Group justify="space-between">
            <Text size="sm">A branch exists. Now add a program with its course fees.</Text>
            <Button component={Link} to="/setup/programs" size="xs">
              Go to Programs
            </Button>
          </Group>
        </Alert>
      )}
      <BranchSection />
    </>
  );
}
