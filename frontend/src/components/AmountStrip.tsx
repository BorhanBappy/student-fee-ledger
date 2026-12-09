import { Card, SimpleGrid, Text } from '@mantine/core';
import { formatTaka } from '../utils/money';

interface Amount {
  label: string;
  value: number;
  color?: string;
}

/** The totals of a screen, side by side so they can be compared. */
export function AmountStrip({ amounts }: { amounts: Amount[] }) {
  return (
    <Card>
      <SimpleGrid cols={{ base: 1, xs: amounts.length }}>
        {amounts.map((amount) => (
          <div key={amount.label}>
            <Text size="sm" c="dimmed">
              {amount.label}
            </Text>
            <Text fw={700} fz={28} c={amount.color} style={{ fontVariantNumeric: 'tabular-nums' }}>
              {formatTaka(amount.value)}
            </Text>
          </div>
        ))}
      </SimpleGrid>
    </Card>
  );
}
