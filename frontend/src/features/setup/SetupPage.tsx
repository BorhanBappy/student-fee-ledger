import { SimpleGrid, Stack, Title } from '@mantine/core';
import { BranchSection } from './BranchSection';
import { ProgramForm } from './ProgramForm';
import { ProgramList } from './ProgramList';

export function SetupPage() {
  return (
    <Stack>
      <Title order={2}>Setup</Title>
      <SimpleGrid cols={{ base: 1, md: 2 }}>
        <Stack>
          <BranchSection />
          <ProgramForm />
        </Stack>
        <ProgramList />
      </SimpleGrid>
    </Stack>
  );
}
