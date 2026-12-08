import { ActionIcon, Button, Card, Group, NumberInput, Stack, TextInput, Title } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState, type FormEvent } from 'react';
import { useCreateProgram } from '../../api/programs';
import { ErrorAlert } from '../../components/ErrorAlert';
import { toNumberOrNull } from '../../utils/numberInput';
import { randomId } from '../../utils/randomId';

interface CourseRow {
  key: string;
  name: string;
  fee: number | string;
}

const emptyRow = (): CourseRow => ({ key: randomId(), name: '', fee: '' });

export function ProgramForm() {
  const createProgram = useCreateProgram();
  const [name, setName] = useState('');
  const [rows, setRows] = useState<CourseRow[]>(() => [emptyRow()]);

  function updateRow(key: string, change: Partial<CourseRow>) {
    setRows((current) => current.map((row) => (row.key === key ? { ...row, ...change } : row)));
  }

  function submit(event: FormEvent) {
    event.preventDefault();
    createProgram.mutate(
      { name, courses: rows.map((row) => ({ name: row.name, fee: toNumberOrNull(row.fee) })) },
      {
        onSuccess: (program) => {
          notifications.show({ color: 'green', message: `Program ${program.name} created.` });
          setName('');
          setRows([emptyRow()]);
        },
      },
    );
  }

  return (
    <Card withBorder>
      <form onSubmit={submit}>
        <Stack>
          <Title order={4}>New program</Title>
          <TextInput label="Program name" value={name} onChange={(e) => setName(e.currentTarget.value)} required />

          {rows.map((row, index) => (
            <Group key={row.key} align="flex-end" wrap="nowrap">
              <TextInput
                label={`Course ${index + 1}`}
                value={row.name}
                onChange={(e) => updateRow(row.key, { name: e.currentTarget.value })}
                required
                style={{ flex: 1 }}
              />
              <NumberInput
                label="Fee (Tk)"
                value={row.fee}
                onChange={(fee) => updateRow(row.key, { fee })}
                min={0}
                allowNegative={false}
                allowDecimal={false}
                thousandSeparator=","
                required
                w={160}
              />
              <ActionIcon
                variant="subtle"
                color="red"
                size="lg"
                mb={4}
                aria-label={`Remove course ${index + 1}`}
                disabled={rows.length === 1}
                onClick={() => setRows((current) => current.filter((r) => r.key !== row.key))}
              >
                ✕
              </ActionIcon>
            </Group>
          ))}

          <Group>
            <Button variant="default" onClick={() => setRows((current) => [...current, emptyRow()])}>
              Add course
            </Button>
            <Button type="submit" loading={createProgram.isPending}>
              Create program
            </Button>
          </Group>
          <ErrorAlert error={createProgram.error} title="The program was not created" />
        </Stack>
      </form>
    </Card>
  );
}
