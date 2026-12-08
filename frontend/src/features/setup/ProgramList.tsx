import { Button, Card, Group, Loader, NumberInput, Stack, Table, Text, Title } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState } from 'react';
import { useChangeCourseFee, usePrograms } from '../../api/programs';
import type { Course } from '../../api/types';
import { ErrorAlert } from '../../components/ErrorAlert';
import { formatTaka } from '../../utils/money';
import { toNumberOrNull } from '../../utils/numberInput';

export function ProgramList() {
  const programs = usePrograms();

  return (
    <Card withBorder>
      <Stack>
        <Title order={4}>Programs and fees</Title>
        <Text size="sm" c="dimmed">
          A new fee applies to new admissions only. Students already admitted keep their fee.
        </Text>

        {programs.isPending && <Loader size="sm" />}
        <ErrorAlert error={programs.error} title="Cannot load the programs" />
        {programs.data?.length === 0 && <Text c="dimmed">No programs yet.</Text>}

        {programs.data?.map((program) => (
          <Stack key={program.id} gap="xs">
            <Text fw={600}>{program.name}</Text>
            <Table>
              <Table.Thead>
                <Table.Tr>
                  <Table.Th>Course</Table.Th>
                  <Table.Th>Fee</Table.Th>
                  <Table.Th />
                </Table.Tr>
              </Table.Thead>
              <Table.Tbody>
                {program.courses.map((course) => (
                  <CourseFeeRow key={course.id} course={course} />
                ))}
              </Table.Tbody>
            </Table>
          </Stack>
        ))}
      </Stack>
    </Card>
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
            variant="subtle"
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
