import { Button, Group, NumberInput, Table, Text, TextInput } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState, type FormEvent } from 'react';
import { useAddCourse, useChangeCourseFee } from '../../api/programs';
import type { Course, Program } from '../../api/types';
import { ErrorAlert } from '../../components/ErrorAlert';
import { Panel } from '../../components/Panel';
import { formatTaka } from '../../utils/money';
import { toNumberOrNull } from '../../utils/numberInput';

/** The courses of one program, with their fees. */
export function CourseList({ program }: { program: Program }) {
  return (
    <Panel
      title={program.name}
      description="A new fee applies to new admissions only. Students already admitted keep their fee."
    >
      <AddCourseForm programId={program.id} />

      {program.courses.length === 0 ? (
        <Text c="dimmed">This program has no course yet. Add the first one above.</Text>
      ) : (
        <Table>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Course</Table.Th>
              <Table.Th w="25%">Fee</Table.Th>
              <Table.Th w="25%" />
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {program.courses.map((course) => (
              <CourseFeeRow key={course.id} course={course} />
            ))}
          </Table.Tbody>
        </Table>
      )}
    </Panel>
  );
}

function AddCourseForm({ programId }: { programId: string }) {
  const addCourse = useAddCourse();
  const [name, setName] = useState('');
  const [fee, setFee] = useState<number | string>('');

  function submit(event: FormEvent) {
    event.preventDefault();
    addCourse.mutate(
      { programId, name, fee: toNumberOrNull(fee) },
      {
        onSuccess: (course) => {
          notifications.show({ color: 'green', message: `Course ${course.name} added.` });
          setName('');
          setFee('');
        },
      },
    );
  }

  return (
    <form onSubmit={submit} className="perforated">
      <Group align="flex-end">
        <TextInput
          label="Course name"
          value={name}
          onChange={(e) => setName(e.currentTarget.value)}
          required
          style={{ flex: 1 }}
          miw={200}
        />
        <NumberInput
          label="Fee (Tk)"
          value={fee}
          onChange={setFee}
          min={0}
          allowNegative={false}
          allowDecimal={false}
          thousandSeparator=","
          required
          w={160}
        />
        <Button type="submit" loading={addCourse.isPending}>
          Add course
        </Button>
      </Group>
      <ErrorAlert error={addCourse.error} title="The course was not added" />
    </form>
  );
}

function CourseFeeRow({ course }: { course: Course }) {
  const changeFee = useChangeCourseFee();
  const [editing, setEditing] = useState(false);
  const [fee, setFee] = useState<number | string>(course.fee);

  function save() {
    changeFee.mutate(
      { courseId: course.id, fee: toNumberOrNull(fee) },
      {
        onSuccess: (updated) => {
          notifications.show({ color: 'green', message: `Fee of ${updated.name} is now ${formatTaka(updated.fee)}.` });
          setEditing(false);
        },
      },
    );
  }

  function cancel() {
    setFee(course.fee);
    changeFee.reset();
    setEditing(false);
  }

  if (!editing) {
    return (
      <Table.Tr>
        <Table.Td>{course.name}</Table.Td>
        <Table.Td>{formatTaka(course.fee)}</Table.Td>
        <Table.Td>
          <Button
            size="xs"
            variant="light"
            onClick={() => {
              setFee(course.fee);
              setEditing(true);
            }}
          >
            Change fee
          </Button>
        </Table.Td>
      </Table.Tr>
    );
  }

  return (
    <Table.Tr>
      <Table.Td>{course.name}</Table.Td>
      <Table.Td>
        <NumberInput
          aria-label={`New fee for ${course.name}`}
          value={fee}
          onChange={setFee}
          min={0}
          allowNegative={false}
          allowDecimal={false}
          thousandSeparator=","
          size="xs"
          w={140}
          error={changeFee.error?.message}
        />
      </Table.Td>
      <Table.Td>
        <Group gap="xs" wrap="nowrap">
          <Button size="xs" onClick={save} loading={changeFee.isPending}>
            Save
          </Button>
          <Button size="xs" variant="default" onClick={cancel} disabled={changeFee.isPending}>
            Cancel
          </Button>
        </Group>
      </Table.Td>
    </Table.Tr>
  );
}
