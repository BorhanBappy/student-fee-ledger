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
