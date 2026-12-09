import { formatTaka } from '../utils/money';

export function Balance({ due }: { due: number }) {
  return due > 0 ? (
    <span className="balance balance-due">{formatTaka(due)}</span>
  ) : (
    <span className="balance balance-paid">Paid</span>
  );
}
