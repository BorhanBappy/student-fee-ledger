// The shapes the backend returns. Money is a whole number of taka.
// Times are ISO 8601 strings with an offset.

export interface Branch {
  id: string;
  name: string;
  code: string;
}

export interface Course {
  id: string;
  name: string;
  fee: number;
}

export interface Program {
  id: string;
  name: string;
  courses: Course[];
}

export interface StudentCourse {
  courseId: string;
  name: string;
  fee: number;
  discount: number;
  payable: number;
}

export interface StudentSummary {
  id: string;
  name: string;
  mobile: string;
  branchName: string;
  programName: string;
  totalPayable: number;
  totalPaid: number;
  due: number;
}

export interface Reversal {
  id: string;
  paymentId: string;
  reason: string;
  reversedAt: string;
}

export interface Payment {
  id: string;
  studentId: string;
  branchId: string;
  branchName: string;
  amount: number;
  receiptNo: string;
  receivedAt: string;
  reversal: Reversal | null;
}

export interface StudentDetails {
  id: string;
  name: string;
  mobile: string;
  branchId: string;
  branchName: string;
  programId: string;
  programName: string;
  discountPercent: number;
  totalFee: number;
  totalDiscount: number;
  totalPayable: number;
  totalPaid: number;
  due: number;
  enrolledAt: string;
  courses: StudentCourse[];
  payments: Payment[];
}

export interface CollectedPayment {
  paymentId: string;
  receiptNo: string;
  studentId: string;
  studentName: string;
  amount: number;
  receivedAt: string;
}

export interface CollectedReversal {
  reversalId: string;
  paymentId: string;
  receiptNo: string;
  studentId: string;
  studentName: string;
  amount: number;
  reason: string;
  receivedAt: string;
  reversedAt: string;
}

export interface CollectionReport {
  branchId: string;
  branchName: string;
  /** YYYY-MM-DD, a day in Dhaka. */
  date: string;
  totalCollected: number;
  totalReversed: number;
  net: number;
  payments: CollectedPayment[];
  reversals: CollectedReversal[];
}

export interface BranchCollection {
  branchId: string;
  branchName: string;
  branchCode: string;
  collected: number;
  reversed: number;
  net: number;
}

export interface PeriodCollection {
  /** YYYY-MM-DD for a day, YYYY-MM for a month, YYYY for a year. */
  key: string;
  collected: number;
  reversed: number;
  net: number;
}

export interface CollectionSummary {
  from: string;
  to: string;
  /** Null when the summary covers all branches. */
  branchId: string | null;
  totalCollected: number;
  totalReversed: number;
  net: number;
  periodUnit: 'day' | 'month' | 'year';
  branches: BranchCollection[];
  periods: PeriodCollection[];
}

export interface ProgramDue {
  programId: string;
  programName: string;
  studentCount: number;
  totalPayable: number;
  totalPaid: number;
  totalDue: number;
}

export interface DueReport {
  branchId: string;
  branchName: string;
  studentCount: number;
  totalPayable: number;
  totalPaid: number;
  totalDue: number;
  programs: ProgramDue[];
}
