import { Button, Loader, Table } from '@mantine/core';
import { useState } from 'react';
import { Link } from 'react-router';
import { usePrograms } from '../../api/programs';
import { ErrorAlert } from '../../components/ErrorAlert';
import { PlusIcon } from '../../components/icons';
import { Panel } from '../../components/Panel';
import { ProgramForm } from './ProgramForm';

export function ProgramList() {
  const programs = usePrograms();
  const [adding, setAdding] = useState(false);

  // With no program yet, the form is the only thing to do, so it is open.
  const empty = programs.data?.length === 0;
  const formOpen = adding || empty;

  return (
    <Panel
      title="Programs"
      description="A program is a batch students are admitted to. Add its courses and fees on the next screen."
      action={
        !formOpen && (
          <Button leftSection={<PlusIcon />} onClick={() => setAdding(true)}>
            New program
          </Button>
        )
      }
    >
      {formOpen && (
        <ProgramForm
          onCreated={() => setAdding(false)}
          onCancel={empty ? undefined : () => setAdding(false)}
        />
      )}

      {programs.isPending && <Loader size="sm" />}
      <ErrorAlert error={programs.error} title="Cannot load the programs" />

      {!!programs.data?.length && (
        <Table>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Program</Table.Th>
              <Table.Th ta="right">Courses</Table.Th>
              <Table.Th w="25%" />
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {programs.data.map((program) => (
              <Table.Tr key={program.id}>
                <Table.Td>{program.name}</Table.Td>
                <Table.Td ta="right">{program.courses.length}</Table.Td>
                <Table.Td ta="right">
                  <Button component={Link} to={`/setup/courses?program=${program.id}`} size="xs" variant="light">
                    Courses and fees
                  </Button>
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      )}
    </Panel>
  );
}
