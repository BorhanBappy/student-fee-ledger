import { Alert, Button, Group, Loader, Select, Text } from '@mantine/core';
import { Link, useSearchParams } from 'react-router';
import { usePrograms } from '../../api/programs';
import { ErrorAlert } from '../../components/ErrorAlert';
import { PageHeader } from '../../components/PageHeader';
import { CourseList } from './CourseList';

export function CoursesTab() {
  const programs = usePrograms();
  const [params, setParams] = useSearchParams();

  const list = programs.data ?? [];
  const selected = list.find((p) => p.id === params.get('program'));

  return (
    <>
      <PageHeader title="Courses and fees" description="Choose a program, then add its courses with their fees." />

      {programs.isPending && <Loader size="sm" />}
      <ErrorAlert error={programs.error} title="Cannot load the programs" />

      {programs.data && list.length === 0 && (
        <Alert color="blue" title="No program yet">
          <Group justify="space-between">
            <Text size="sm">Create a program first. Courses belong to a program.</Text>
            <Button component={Link} to="/setup/programs" size="xs">
              Go to Programs
            </Button>
          </Group>
        </Alert>
      )}

      {list.length > 0 && (
        <Select
          label="Program"
          placeholder="Choose a program"
          data={list.map((p) => ({ value: p.id, label: p.name }))}
          value={selected?.id ?? null}
          onChange={(value) => setParams(value ? { program: value } : {}, { replace: true })}
          allowDeselect={false}
          maw={420}
        />
      )}

      {selected && <CourseList program={selected} />}
    </>
  );
}
