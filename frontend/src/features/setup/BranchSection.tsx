import { Button, Group, Loader, Table, TextInput } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState, type FormEvent } from 'react';
import { useBranches, useCreateBranch } from '../../api/branches';
import { ErrorAlert } from '../../components/ErrorAlert';
import { PlusIcon } from '../../components/icons';
import { Panel } from '../../components/Panel';

export function BranchSection() {
  const branches = useBranches();
  const createBranch = useCreateBranch();
  const [adding, setAdding] = useState(false);
  const [name, setName] = useState('');
  const [code, setCode] = useState('');

  // With no branch yet, the form is the only thing to do, so it is open.
  const empty = branches.data?.length === 0;
  const formOpen = adding || empty;

  function close() {
    setAdding(false);
    setName('');
    setCode('');
    createBranch.reset();
  }

  function submit(event: FormEvent) {
    event.preventDefault();
    createBranch.mutate(
      { name, code: code.trim() || undefined },
      {
        onSuccess: (branch) => {
          notifications.show({ color: 'green', message: `Branch ${branch.name} (${branch.code}) created.` });
          close();
        },
      },
    );
  }

  return (
    <Panel
      title="Branches"
      description="The 3-digit code starts every receipt number of the branch."
      action={
        !formOpen && (
          <Button leftSection={<PlusIcon />} onClick={() => setAdding(true)}>
            Add branch
          </Button>
        )
      }
    >
      {formOpen && (
        <form onSubmit={submit} className="perforated">
          <Group align="flex-end">
            <TextInput
              label="Branch name"
              value={name}
              onChange={(e) => setName(e.currentTarget.value)}
              required
              autoFocus={adding}
              style={{ flex: 1 }}
              miw={200}
            />
            <TextInput
              label="Code (optional)"
              placeholder="Automatic"
              value={code}
              onChange={(e) => setCode(e.currentTarget.value)}
              maxLength={3}
              w={140}
            />
            <Button type="submit" loading={createBranch.isPending}>
              Create branch
            </Button>
            {!empty && (
              <Button variant="default" onClick={close} disabled={createBranch.isPending}>
                Cancel
              </Button>
            )}
          </Group>
        </form>
      )}
      <ErrorAlert error={createBranch.error} title="The branch was not created" />

      {branches.isPending && <Loader size="sm" />}
      <ErrorAlert error={branches.error} title="Cannot load the branches" />
      {!!branches.data?.length && (
        <Table>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Name</Table.Th>
              <Table.Th ta="right">Code</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {branches.data.map((b) => (
              <Table.Tr key={b.id}>
                <Table.Td>{b.name}</Table.Td>
                <Table.Td ta="right" ff="monospace">
                  {b.code}
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
      )}
    </Panel>
  );
}
