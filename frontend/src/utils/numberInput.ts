/** Mantine's NumberInput gives a number, or a string while the field is empty or half typed. */
export function toNumberOrNull(value: number | string): number | null {
  return typeof value === 'number' ? value : null;
}
