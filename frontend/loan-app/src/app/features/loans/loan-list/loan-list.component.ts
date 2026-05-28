import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { LoanService } from '../../../core/services/loan.service';
import { AuthService } from '../../../core/services/auth.service';
import { Loan } from '../../../models/loan.model';

@Component({
  selector: 'app-loan-list',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, FormsModule],
  templateUrl: './loan-list.component.html',
  styleUrl: './loan-list.component.scss'
})
export class LoanListComponent implements OnInit {
  private readonly loanService = inject(LoanService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly username = this.auth.username;

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

  loans = signal<Loan[]>([]);
  loading = signal(true);
  error = signal('');

  // Create Loan modal
  showCreateModal = signal(false);
  creating = signal(false);
  newAmount = 0;
  newApplicant = '';
  createError = signal('');

  // Payment modal
  showPaymentModal = signal(false);
  paymentLoan = signal<Loan | null>(null);
  paymentAmount = 0;
  paymentProcessing = signal(false);
  paymentError = signal('');

  ngOnInit(): void {
    this.loadLoans();
  }

  loadLoans(): void {
    this.loading.set(true);
    this.error.set('');
    this.loanService.getLoans().subscribe({
      next: (loans) => {
        this.loans.set(loans);
        this.loading.set(false);
      },
      error: (err: Error) => {
        this.error.set(err.message || 'Failed to load loans. Make sure the API is running.');
        this.loading.set(false);
      }
    });
  }

  // ── Create Loan ──────────────────────────────────────────────────────────
  openCreateModal(): void {
    this.newAmount = 0;
    this.newApplicant = '';
    this.createError.set('');
    this.showCreateModal.set(true);
  }

  submitCreateLoan(): void {
    if (this.newAmount <= 0 || !this.newApplicant.trim()) {
      this.createError.set('Please fill in all required fields.');
      return;
    }
    this.creating.set(true);
    this.createError.set('');
    this.loanService.createLoan({ amount: this.newAmount, applicantName: this.newApplicant }).subscribe({
      next: (loan) => {
        this.loans.update(loans => [...loans, loan]);
        this.creating.set(false);
        this.showCreateModal.set(false);
      },
      error: (err: Error) => {
        this.createError.set(err.message);
        this.creating.set(false);
      }
    });
  }

  // ── Process Payment ──────────────────────────────────────────────────────
  openPaymentModal(loan: Loan): void {
    this.paymentLoan.set(loan);
    this.paymentAmount = 0;
    this.paymentError.set('');
    this.showPaymentModal.set(true);
  }

  submitPayment(): void {
    const loan = this.paymentLoan();
    if (!loan || this.paymentAmount <= 0) {
      this.paymentError.set('Enter a valid payment amount.');
      return;
    }
    this.paymentProcessing.set(true);
    this.paymentError.set('');
    this.loanService.processPayment(loan.id, { amount: this.paymentAmount }).subscribe({
      next: (updated) => {
        this.loans.update(loans =>
          loans.map(l => l.id === updated.id ? updated : l));
        this.paymentProcessing.set(false);
        this.showPaymentModal.set(false);
      },
      error: (err: Error) => {
        this.paymentError.set(err.message);
        this.paymentProcessing.set(false);
      }
    });
  }

  get activeLoanCount(): number {
    return this.loans().filter(l => l.status === 'active').length;
  }

  get totalPortfolio(): number {
    return this.loans().reduce((sum, l) => sum + l.amount, 0);
  }
}
