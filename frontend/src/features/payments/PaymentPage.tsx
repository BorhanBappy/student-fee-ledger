import { Alert, Button, Card, Group, Loader, Stack, Table, Text, TextInput } from '@mantine/core';
import { useDebouncedValue } from '@mantine/hooks';
import { useState } from 'react';
import { useSearchParams } from 'react-router';
import { useStudent, useStudents } from '../../api/students';
import { AmountStrip } from '../../components/AmountStrip';
import { Balance } from '../../components/Balance';
import { ErrorAlert } from '../../components/ErrorAlert';
import { PageHeader } from '../../components/PageHeader';
import { PaymentForm } from '../student-details/PaymentForm';

export function PaymentPage() {
  // The chosen student lives in the address, so a refresh keeps the student.
  const [params, setParams] = useSearchParams();
  const studentId = params.get('student');

  return (
    <Stack maw={880} mx="auto" gap="lg">
      <PageHeader title="Payment" description="Find the student, then receive the payment at your branch." />
      {studentId ? (
        <ChosenStudent studentId={studentId} onAnother={() => setParams({}, { replace: true })} />
      ) : (
        <FindStudent onChoose={(id) => setParams({ student: id }, { replace: true })} />
      )}
    </Stack>
  );
}

function FindStudent({ onChoose }: { onChoose: (studentId: string) => void }) {
  const [search, setSearch] = useState('');
  const [debounced] = useDebouncedValue(search.trim(), 300);
  const students = useStudents(debounced);

  return (
    <Card>
      <Stack>
        <TextInput
          label="Student"
          placeholder="Search by name or mobile"
          value={search}
          onChange={(e) => setSearch(e.currentTarget.value)}
          rightSection={students.isFetching ? <Loader size="xs" /> : null}
          autoFocus
          maw={360}
        />
        <ErrorAlert error={students.error} title="Cannot load the students" />
        {students.isPending && <Loader />}
        {students.data?.length === 0 && (
          <Text c="dimmed">{debounced ? 'No student matches this search.' : 'No students yet.'}</Text>
        )}

        {!!students.data?.length && (
          <Table.ScrollContainer minWidth={640}>
            <Table>
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Name</Table.Th>
                  <Table.Th>Mobile</Table.Th>
                  <Table.Th>Program</Table.Th>
                  <Table.Th ta="right">Due</Table.Th>
                  <Table.Th />
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {students.data.map((s) => (
                  <Table.Tr key={s.id}>
                    <Table.Td>{s.name}</Table.Td>
                    <Table.Td>{s.mobile}</Table.Td>
                    <Table.Td>{s.programName}</Table.Td>
                    <Table.Td ta="right">
                      <Balance due={s.due} />
                    </Table.Td>
                    <Table.Td ta="right">
                      <Button size="xs" variant="light" onClick={() => onChoose(s.id)}>
                        Take payment
                      </Button>
                    </Table.Td>
                  </Table.Tr>
                ))}
              </Table.Tbody>
            </Table>
          </Table.ScrollContainer>
        )}
      </Stack>
    </Card>
  );
}

function ChosenStudent({ studentId, onAnother }: { studentId: string; onAnother: () => void }) {
  const student = useStudent(studentId);

  if (student.isPending) {
    return <Loader />;
  }

  if (student.isError) {
    return (
      <Stack align="flex-start">
        <Alert color="yellow" title="Cannot load the student">
          {student.error.message}
        </Alert>
        <Button variant="default" onClick={onAnother}>
          Find another student
        </Button>
      </Stack>
    );
  }

  const s = student.data;

  return (
    <Stack gap="lg">
      <Group justify="space-between" align="flex-start">
        <div>
          <Text fw={700} fz="lg">
            {s.name}
          </Text>
          <Text c="dimmed">
            {s.mobile} · {s.programName} · admitted at {s.branchName}
          </Text>
        </div>
        <Button variant="default" onClick={onAnother}>
          Take another payment
        </Button>
      </Group>

      <AmountStrip
        amounts={[
          { label: 'Payable', value: s.totalPayable },
          { label: 'Paid', value: s.totalPaid, color: 'var(--paid-ink)' },
          { label: 'Due', value: s.due, color: s.due > 0 ? 'var(--due-ink)' : 'var(--paid-ink)' },
        ]}
      />

      <PaymentForm key={s.id} student={s} />
    </Stack>
  );
}
