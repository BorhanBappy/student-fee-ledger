import { Button, Group, TextInput } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState, type FormEvent } from 'react';
import { useCreateProgram } from '../../api/programs';
import type { Program } from '../../api/types';
import { ErrorAlert } from '../../components/ErrorAlert';

interface ProgramFormProps {
  onCreated: (program: Program) => void;
  onCancel?: () => void;
}

/** A program starts with a name only. Its courses and fees are added on the Courses screen. */
export function ProgramForm({ onCreated, onCancel }: ProgramFormProps) {
  const createProgram = useCreateProgram();
  const [name, setName] = useState('');

  function submit(event: FormEvent) {
    event.preventDefault();
    createProgram.mutate(
      { name },
      {
        onSuccess: (program) => {
          notifications.show({ color: 'green', message: `Program ${program.name} created.` });
          setName('');
          onCreated(program);
        },
      },
    );
  }

  return (
    <form onSubmit={submit} className="perforated">
      <Group align="flex-end">
        <TextInput
          label="Program name"
          placeholder="Web Development - Spring 2027 Batch"
          value={name}
          onChange={(e) => setName(e.currentTarget.value)}
          required
          style={{ flex: 1 }}
          miw={240}
        />
        <Button type="submit" loading={createProgram.isPending}>
          Create program
        </Button>
        {onCancel && (
          <Button variant="default" onClick={onCancel} disabled={createProgram.isPending}>
            Cancel
          </Button>
        )}
      </Group>
      <ErrorAlert error={createProgram.error} title="The program was not created" />
    </form>
  );
}
