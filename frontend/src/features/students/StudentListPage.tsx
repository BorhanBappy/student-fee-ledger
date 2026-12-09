import { Anchor, Button, Card, Loader, Stack, Table, Text, TextInput } from '@mantine/core';
import { useDebouncedValue } from '@mantine/hooks';
import { Link, useSearchParams } from 'react-router';
import { useStudents } from '../../api/students';
import { Balance } from '../../components/Balance';
import { ErrorAlert } from '../../components/ErrorAlert';
import { PlusIcon } from '../../components/icons';
import { PageHeader } from '../../components/PageHeader';
import { formatTaka } from '../../utils/money';

export function StudentListPage() {
  // The search lives in the address, so "back" from a student returns to the same results.
  const [params, setParams] = useSearchParams();
  const search = params.get('search') ?? '';
  const [debouncedSearch] = useDebouncedValue(search.trim(), 300);
  const students = useStudents(debouncedSearch);

  return (
    <Stack gap="lg">
      <PageHeader
        title="Students"
        description="Open a student to take a payment or see the history."
        action={
          <Button component={Link} to="/admission" leftSection={<PlusIcon />}>
            New admission
          </Button>
        }
      />

      <ErrorAlert error={students.error} title="Cannot load the students" />

      <Card>
        <Stack>
          <TextInput
          aria-label="Search"
          placeholder="Search by name or mobile"
          value={search}
          onChange={(e) => setParams(e.currentTarget.value ? { search: e.currentTarget.value } : {}, { replace: true })}
          rightSection={students.isFetching ? <Loader size="xs" /> : null}
          maw={360}
        />
      {students.isPending && <Loader />}
      {students.data?.length === 0 && (
        <Text c="dimmed">
          {debouncedSearch ? 'No student matches this search.' : 'No students yet. Use "New admission" to add one.'}
        </Text>
      )}

      {!!students.data?.length && (
        <Table.ScrollContainer minWidth={760}>
        <Table>
          <Table.Thead>
            <Table.Tr>
              <Table.Th>Name</Table.Th>
              <Table.Th>Mobile</Table.Th>
              <Table.Th>Branch</Table.Th>
              <Table.Th>Program</Table.Th>
              <Table.Th ta="right">Payable</Table.Th>
              <Table.Th ta="right">Paid</Table.Th>
              <Table.Th ta="right">Due</Table.Th>
            </Table.Tr>
          </Table.Thead>
          <Table.Tbody>
            {students.data.map((s) => (
              <Table.Tr key={s.id}>
                <Table.Td>
                  <Anchor component={Link} to={`/students/${s.id}`}>
                    {s.name}
                  </Anchor>
                </Table.Td>
                <Table.Td>{s.mobile}</Table.Td>
                <Table.Td>{s.branchName}</Table.Td>
                <Table.Td>{s.programName}</Table.Td>
                <Table.Td ta="right">{formatTaka(s.totalPayable)}</Table.Td>
                <Table.Td ta="right">{formatTaka(s.totalPaid)}</Table.Td>
                <Table.Td ta="right">
                  <Balance due={s.due} />
                </Table.Td>
              </Table.Tr>
            ))}
          </Table.Tbody>
        </Table>
        </Table.ScrollContainer>
      )}
        </Stack>
      </Card>
    </Stack>
  );
}
