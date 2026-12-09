import { Alert, Anchor, Grid, Loader, Stack } from '@mantine/core';
import { Link, useParams } from 'react-router';
import { ApiError } from '../../api/client';
import { useStudent } from '../../api/students';
import { AmountStrip } from '../../components/AmountStrip';
import { ErrorAlert } from '../../components/ErrorAlert';
import { BackIcon } from '../../components/icons';
import { PageHeader } from '../../components/PageHeader';
import { Panel } from '../../components/Panel';
import { formatDhakaDateTime } from '../../utils/dhakaTime';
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
    <Stack gap="lg">
      <Stack gap="xs" align="flex-start">
        <Anchor component={Link} to="/students" size="sm" display="inline-flex" style={{ gap: 6, alignItems: 'center' }}>
          <BackIcon /> Students
        </Anchor>
        <PageHeader
          title={s.name}
          description={`${s.mobile} · ${s.programName} · admitted at ${s.branchName} on ${formatDhakaDateTime(s.enrolledAt)}`}
        />
      </Stack>

      <AmountStrip
        amounts={[
          { label: 'Payable', value: s.totalPayable },
          { label: 'Paid', value: s.totalPaid, color: 'var(--paid-ink)' },
          { label: 'Due', value: s.due, color: s.due > 0 ? 'var(--due-ink)' : 'var(--paid-ink)' },
        ]}
      />

      <Grid>
        <Grid.Col span={{ base: 12, md: 7 }}>
          <Panel title="Courses">
            <StudentCourseTable student={s} />
          </Panel>
        </Grid.Col>
        <Grid.Col span={{ base: 12, md: 5 }}>
          <PaymentForm key={s.id} student={s} />
        </Grid.Col>
      </Grid>

      <PaymentTable student={s} payments={s.payments} />
    </Stack>
  );
}
