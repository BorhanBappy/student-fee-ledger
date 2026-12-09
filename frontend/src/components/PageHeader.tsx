import { Group, Text, Title } from '@mantine/core';
import type { ReactNode } from 'react';

/** The top of every screen: what it is, what it is for, and its main action. */
export function PageHeader({ title, description, action }: { title: string; description?: ReactNode; action?: ReactNode }) {
  return (
    <Group justify="space-between" align="flex-end">
      <div>
        <Title order={2}>{title}</Title>
        {description && <Text c="dimmed">{description}</Text>}
      </div>
      {action}
    </Group>
  );
}
