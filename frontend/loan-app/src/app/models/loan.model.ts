export type LoanStatus = 'active' | 'paid';

export interface Loan {
  id: string;
  amount: number;
  currentBalance: number;
  applicantName: string;
  status: LoanStatus;
  createdAt: string;
  updatedAt: string;
}

export interface CreateLoanRequest {
  amount: number;
  applicantName: string;
}

export interface PaymentRequest {
  amount: number;
}

export interface ApiError {
  type: string;
  message?: string;
  errors?: { field: string; message: string }[];
}
