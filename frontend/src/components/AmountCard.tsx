import { Group, Paper, Text } from '@mantine/core';
import { formatTaka } from '../utils/money';

export function AmountCard({ label, value, color }: { label: string; value: number; color?: string }) {
  return (
    <Paper withBorder p="md">
      <Group justify="space-between">
        <Text c="dimmed">{label}</Text>
        <Text fw={700} size="xl" c={color}>
          {formatTaka(value)}
        </Text>
      </Group>
    </Paper>
  );
}
