import { Button, type ButtonProps } from '@mantine/core';
import { useEffect, useState } from 'react';
import { createPortal } from 'react-dom';
import type { Payment, StudentDetails } from '../api/types';
import { formatDhakaDateTime } from '../utils/dhakaTime';
import { formatTaka } from '../utils/money';
import { PrintIcon } from './icons';
import { ReceiptNo } from './ReceiptNo';

/**
 * Prints the receipt of one payment. The receipt is added to the page only while printing, and the print
 * style sheet hides everything else, so the paper shows the receipt alone.
 */
export function PrintReceiptButton({
  student,
  payment,
  ...buttonProps
}: { student: StudentDetails; payment: Payment } & ButtonProps) {
  const [printing, setPrinting] = useState(false);

  useEffect(() => {
    if (!printing) {
      return;
    }

    const done = () => setPrinting(false);
    window.addEventListener('afterprint', done, { once: true });
    window.print();

    return () => window.removeEventListener('afterprint', done);
  }, [printing]);

  return (
    <>
      <Button leftSection={<PrintIcon />} onClick={() => setPrinting(true)} {...buttonProps}>
        Print receipt
      </Button>
      {printing && createPortal(<ReceiptSheet student={student} payment={payment} />, document.body)}
    </>
  );
}

function ReceiptSheet({ student, payment }: { student: StudentDetails; payment: Payment }) {
  return (
    <div className="print-root">
      <div className="receipt-sheet">
        <h1>Fee Ledger</h1>
        <p className="receipt-title">Payment receipt</p>

        <dl>
          <dt>Receipt no.</dt>
          <dd>
            <ReceiptNo value={payment.receiptNo} />
          </dd>
          <dt>Received at</dt>
          <dd>{formatDhakaDateTime(payment.receivedAt)} (Dhaka time)</dd>
          <dt>Branch</dt>
          <dd>{payment.branchName}</dd>
          <dt>Student</dt>
          <dd>{student.name}</dd>
          <dt>Mobile</dt>
          <dd>{student.mobile}</dd>
          <dt>Program</dt>
          <dd>{student.programName}</dd>
        </dl>

        <p className="receipt-amount">
          Amount received <strong>{formatTaka(payment.amount)}</strong>
        </p>

        <dl>
          <dt>Total payable</dt>
          <dd>{formatTaka(student.totalPayable)}</dd>
          <dt>Total paid</dt>
          <dd>{formatTaka(student.totalPaid)}</dd>
          <dt>Due</dt>
          <dd>{formatTaka(student.due)}</dd>
        </dl>
        <p className="receipt-note">Paid and due are the figures at the time of printing.</p>
      </div>
    </div>
  );
}
