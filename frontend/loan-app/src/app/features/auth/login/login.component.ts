import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  // Pre-filled with the seeded admin credentials for easy demo evaluation.
  username = 'admin';
  password = 'Admin@123';
  loading = signal(false);
  error = signal('');

  submit(): void {
    if (!this.username.trim() || !this.password) {
      this.error.set('Enter your username and password.');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.auth.login({ username: this.username.trim(), password: this.password }).subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/']);
      },
      error: (err: HttpErrorResponse) => {
        this.loading.set(false);
        this.error.set(this.readError(err));
      }
    });
  }

  private readError(err: HttpErrorResponse): string {
    return err?.error?.detail
      ?? err?.error?.title
      ?? (err?.status === 401 ? 'Invalid username or password.' : 'Login failed. Please try again.');
  }
}
