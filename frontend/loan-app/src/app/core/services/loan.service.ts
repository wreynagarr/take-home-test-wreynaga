import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';
import { Loan, CreateLoanRequest, PaymentRequest } from '../../models/loan.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class LoanService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/loans`;

  getLoans(): Observable<Loan[]> {
    return this.http.get<Loan[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  getLoan(id: string): Observable<Loan> {
    return this.http.get<Loan>(`${this.apiUrl}/${id}`).pipe(
      catchError(this.handleError)
    );
  }

  createLoan(req: CreateLoanRequest): Observable<Loan> {
    return this.http.post<Loan>(this.apiUrl, req).pipe(
      catchError(this.handleError)
    );
  }

  processPayment(id: string, req: PaymentRequest): Observable<Loan> {
    return this.http.post<Loan>(`${this.apiUrl}/${id}/payment`, req).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    // The API returns RFC 7807 problem responses (detail/title) plus a validation errors array.
    const message = error.error?.detail
      ?? error.error?.title
      ?? error.error?.message
      ?? error.error?.errors?.[0]?.message
      ?? 'An unexpected error occurred.';
    return throwError(() => new Error(message));
  }
}
