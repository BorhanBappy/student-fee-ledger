const taka = new Intl.NumberFormat('en-US', { maximumFractionDigits: 0 });

/** Formats a whole number of taka, for example "Tk 12,500". */
export function formatTaka(amount: number): string {
  return `Tk ${taka.format(amount)}`;
}
