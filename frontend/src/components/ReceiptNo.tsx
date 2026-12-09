/** A receipt number, printed like the serial of a receipt book. */
export function ReceiptNo({ value }: { value: string }) {
  return <span className="serial">{value}</span>;
}
