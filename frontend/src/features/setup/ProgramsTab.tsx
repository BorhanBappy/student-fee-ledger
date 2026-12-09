import { Alert, Button, Group, Text } from '@mantine/core';
import { Link } from 'react-router';
import { usePrograms } from '../../api/programs';
import { PageHeader } from '../../components/PageHeader';
import { ProgramList } from './ProgramList';

export function ProgramsTab() {
  const programs = usePrograms();
  const needsCourses = !!programs.data?.length && programs.data.every((p) => p.courses.length === 0);

  return (
    <>
      <PageHeader title="Programs" description="Create a program. Its courses and fees come next." />
      {needsCourses && (
        <Alert color="blue" title="Next: add courses">
          <Group justify="space-between">
            <Text size="sm">A program exists but has no course yet.</Text>
            <Button component={Link} to="/setup/courses" size="xs">
              Go to Courses and fees
            </Button>
          </Group>
        </Alert>
      )}
      <ProgramList />
    </>
  );
}
