import { Button, Card, Group, Stack, Table, Text, TextInput, Title } from '@mantine/core';
import { notifications } from '@mantine/notifications';
import { useState, type FormEvent } from 'react';
import { useBranches, useCreateBranch } from '../../api/branches';
import { ErrorAlert } from '../../components/ErrorAlert';

export function BranchSection() {
  const branches = useBranches();
  const createBranch = useCreateBranch();
  const [name, setName] = useState('');
  const [code, setCode] = useState('');

  function submit(event: FormEvent) {
    event.preventDefault();
    createBranch.mutate(
      { name, code: code.trim() || undefined },
      {
        onSuccess: (branch) => {
          notifications.show({ color: 'green', message: `Branch ${branch.name} (${branch.code}) created.` });
          setName('');
          setCode('');
        },
      },
    );
  }

  return (
    <Card withBorder>
      <Stack>
        <Title order={4}>Branches</Title>

        <form onSubmit={submit}>
          <Group align="flex-end">
            <TextInput label="Name" value={name} onChange={(e) => setName(e.currentTarget.value)} required />
            <TextInput
              label="Code"
              description="3 digits, optional"
              value={code}
              onChange={(e) => setCode(e.currentTarget.value)}
              maxLength={3}
              w={120}
            />
            <Button type="submit" loading={createBranch.isPending}>
              Create branch
            </Button>
          </Group>
        </form>
        <ErrorAlert error={createBranch.error} title="The branch was not created" />

        <ErrorAlert error={branches.error} title="Cannot load the branches" />
        {branches.data?.length === 0 && <Text c="dimmed">No branches yet.</Text>}
        {!!branches.data?.length && (
          <Table striped>
            <Table.Thead>
              <Table.Tr>
                <Table.Th>Name</Table.Th>
                <Table.Th>Code</Table.Th>
              </Table.Tr>
            </Table.Thead>
            <Table.Tbody>
              {branches.data.map((b) => (
                <Table.Tr key={b.id}>
                  <Table.Td>{b.name}</Table.Td>
                  <Table.Td>{b.code}</Table.Td>
                </Table.Tr>
              ))}
            </Table.Tbody>
          </Table>
        )}
      </Stack>
    </Card>
  );
}
