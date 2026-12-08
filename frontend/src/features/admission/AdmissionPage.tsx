import {
  Button,
  Card,
  Checkbox,
  Group,
  NumberInput,
  Select,
  SimpleGrid,
  Stack,
  Text,
  TextInput,
  Title,
} from '@mantine/core';
import { useState, type FormEvent } from 'react';
import { Link } from 'react-router';
import { usePrograms } from '../../api/programs';
import { useAdmitStudent } from '../../api/students';
import type { StudentDetails } from '../../api/types';
import { useSelectedBranch } from '../../branch/useSelectedBranch';
import { ErrorAlert } from '../../components/ErrorAlert';
import { NeedBranch } from '../../components/NeedBranch';
import { formatTaka } from '../../utils/money';
import { toNumberOrNull } from '../../utils/numberInput';
import { StudentCourseTable } from '../students/StudentCourseTable';

export function AdmissionPage() {
  const [admitted, setAdmitted] = useState<StudentDetails | null>(null);

  return (
    <Stack maw={720}>
      <Title order={2}>Admission</Title>
      {admitted ? (
        <AdmissionResult student={admitted} onNext={() => setAdmitted(null)} />
      ) : (
        <AdmissionForm onAdmitted={setAdmitted} />
      )}
    </Stack>
  );
}

function AdmissionForm({ onAdmitted }: { onAdmitted: (student: StudentDetails) => void }) {
  const { branch } = useSelectedBranch();
  const programs = usePrograms();
  const admit = useAdmitStudent();

  const [name, setName] = useState('');
  const [mobile, setMobile] = useState('');
  const [programId, setProgramId] = useState<string | null>(null);
  const [courseIds, setCourseIds] = useState<string[]>([]);
  const [discountPercent, setDiscountPercent] = useState<number | string>(0);

  const program = programs.data?.find((p) => p.id === programId);
  const totalFee = (program?.courses ?? [])
    .filter((c) => courseIds.includes(c.id))
    .reduce((sum, c) => sum + c.fee, 0);

  function selectProgram(id: string | null) {
    setProgramId(id);
    // Start with every course of the program; the cashier can untick some.
    setCourseIds(programs.data?.find((p) => p.id === id)?.courses.map((c) => c.id) ?? []);
  }

  function submit(event: FormEvent) {
    event.preventDefault();
    if (!branch || !programId) {
      return;
    }

    admit.mutate(
      { name, mobile, branchId: branch.id, programId, courseIds, discountPercent: toNumberOrNull(discountPercent) },
      { onSuccess: onAdmitted },
    );
  }

  return (
    <Card withBorder>
      <form onSubmit={submit}>
        <Stack>
          {!branch && <NeedBranch action="admit a student" />}

          <SimpleGrid cols={{ base: 1, sm: 2 }}>
            <TextInput label="Student name" value={name} onChange={(e) => setName(e.currentTarget.value)} required />
            <TextInput
              label="Mobile"
              type="tel"
              placeholder="01712345678"
              value={mobile}
              onChange={(e) => setMobile(e.currentTarget.value)}
              required
            />
          </SimpleGrid>

          <Select
            label="Program"
            placeholder={programs.isPending ? 'Loading programs...' : 'Select a program'}
            data={(programs.data ?? []).map((p) => ({ value: p.id, label: p.name }))}
            value={programId}
            onChange={selectProgram}
            searchable
            required
          />
          <ErrorAlert error={programs.error} title="Cannot load the programs" />

          {program && (
            <Checkbox.Group label="Courses" value={courseIds} onChange={setCourseIds} required>
              <Stack gap="xs" mt="xs">
                {program.courses.map((course) => (
                  <Checkbox key={course.id} value={course.id} label={`${course.name}: ${formatTaka(course.fee)}`} />
                ))}
              </Stack>
            </Checkbox.Group>
          )}

          <NumberInput
            label="Discount (%)"
            value={discountPercent}
            onChange={setDiscountPercent}
            min={0}
            max={100}
            decimalScale={2}
            allowNegative={false}
            clampBehavior="strict"
            w={160}
          />

          <Group justify="space-between">
            <Text>
              Total fee: <b>{formatTaka(totalFee)}</b>
            </Text>
            <Button type="submit" loading={admit.isPending} disabled={!branch || courseIds.length === 0}>
              Admit student
            </Button>
          </Group>
          <ErrorAlert error={admit.error} title="The student was not admitted" />
        </Stack>
      </form>
    </Card>
  );
}

function AdmissionResult({ student, onNext }: { student: StudentDetails; onNext: () => void }) {
  return (
    <Card withBorder>
      <Stack>
        <Text>
          <b>{student.name}</b> ({student.mobile}) is admitted to <b>{student.programName}</b> at{' '}
          {student.branchName}.
        </Text>
        <StudentCourseTable student={student} />
        <Group>
          <Button component={Link} to={`/students/${student.id}`}>
            Open student account
          </Button>
          <Button variant="default" onClick={onNext}>
            Admit another student
          </Button>
        </Group>
      </Stack>
    </Card>
  );
}
