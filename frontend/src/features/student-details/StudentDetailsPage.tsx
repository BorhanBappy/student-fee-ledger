import { Alert, Anchor, Card, Grid, Group, Loader, Paper, SimpleGrid, Stack, Text, Title } from '@mantine/core';
import { Link, useParams } from 'react-router';
import { ApiError } from '../../api/client';
import { useStudent } from '../../api/students';
import { ErrorAlert } from '../../components/ErrorAlert';
import { formatDhakaDateTime } from '../../utils/dhakaTime';
import { formatTaka } from '../../utils/money';
import { StudentCourseTable } from '../students/StudentCourseTable';
import { PaymentForm } from './PaymentForm';
import { PaymentTable } from './PaymentTable';

export function StudentDetailsPage() {
  const { studentId = '' } = useParams();
  const student = useStudent(studentId);

  if (student.isPending) {
    return <Loader />;
  }

  if (student.isError) {
    const notFound = student.error instanceof ApiError && student.error.status === 404;
    return (
      <Stack align="flex-start">
        {notFound ? (
          <Alert color="yellow" title="Student not found">
            There is no student with this address.
          </Alert>
        ) : (
          <ErrorAlert error={student.error} title="Cannot load the student" />
        )}
        <Anchor component={Link} to="/students">
          Back to students
        </Anchor>
      </Stack>
    );
  }

  const s = student.data;

  return (
    <Stack>
      <div>
        <Anchor component={Link} to="/students" size="sm">
          ← Students
        </Anchor>
        <Title order={2}>{s.name}</Title>
        <Text c="dimmed">
          {s.mobile} · {s.programName} · admitted at {s.branchName} on {formatDhakaDateTime(s.enrolledAt)}
        </Text>
      </div>

      <SimpleGrid cols={{ base: 1, sm: 3 }}>
        <Amount label="Payable" value={s.totalPayable} />
        <Amount label="Paid" value={s.totalPaid} />
        <Amount label="Due" value={s.due} color={s.due > 0 ? 'red' : 'green'} />
      </SimpleGrid>

      <Grid>
        <Grid.Col span={{ base: 12, md: 7 }}>
          <Card withBorder>
            <StudentCourseTable student={s} />
          </Card>
        </Grid.Col>
        <Grid.Col span={{ base: 12, md: 5 }}>
          <PaymentForm key={s.id} student={s} />
        </Grid.Col>
      </Grid>

      <PaymentTable payments={s.payments} />
    </Stack>
  );
}

function Amount({ label, value, color }: { label: string; value: number; color?: string }) {
  return (
    <Paper withBorder p="md">
      <Group justify="space-between">
        <Text c="dimmed">{label}</Text>
        <Text fw={700} size="xl" c={color}>
          {formatTaka(value)}
        </Text>
      </Group>
    </Paper>
  );
}
