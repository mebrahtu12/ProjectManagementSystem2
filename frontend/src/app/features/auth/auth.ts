import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { afterNextRender, Component, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { Organizations } from '../organizations/organizations';
interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: {
    id: string;
    fullName: string;
  };
}
const sessionKey = 'project-management-session';

@Component({
  selector: 'app-auth',
  templateUrl: './auth.html',
  styleUrl: './auth.css',
  imports: [Organizations],
})
export class Auth {
  private readonly http = inject(HttpClient);

  readonly session = signal<AuthResponse | null>(null);
  readonly registering = signal(false);
  readonly submitting = signal(false);
  readonly checkingSession = signal(true);
  readonly error = signal('');
readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);
  readonly fieldErrors = signal<Record<string, string>>({});

  constructor() {
    afterNextRender(() => {
      document.documentElement.dataset['theme'] = 'dark';
      try { localStorage.removeItem('pms-theme'); } catch { /* ignore */ }
      try {
        const saved = sessionStorage.getItem(sessionKey);

        if (saved) {
          const session = JSON.parse(saved) as AuthResponse;

       if (
              session.accessToken &&
              session.user?.id &&
              session.user?.fullName &&
              Date.parse(session.expiresAt) > Date.now()
            ) {
            this.session.set(session);
          } else {
            sessionStorage.removeItem(sessionKey);
          }
        }
      } catch {
        this.error.set('Could not restore your session. Please sign in again.');
      } finally {
        this.checkingSession.set(false);
      }
    });
  }

toggleMode(form: HTMLFormElement): void {
    form.reset();
    this.error.set('');
    this.registering.update(registering => !registering);
  }

  submit(
    event: Event,
    email: string,
    password: string,
    fullName: string,
    confirmPassword: string,
  ): void {
    event.preventDefault();
    if (this.submitting()) return;

    this.error.set('');
    const registering = this.registering();
    const name = fullName.trim();

    const errors: Record<string, string> = {};
    const cleanEmail = email.trim().toLowerCase();
    if (!cleanEmail) errors['email'] = 'Email is required.';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(cleanEmail)) errors['email'] = 'Enter a valid email address, for example you@company.com.';
    if (!password) errors['password'] = 'Password is required.';
    else if (registering && password.length < 8) errors['password'] = 'Password must be at least 8 characters.';
    if (registering && name.length < 3) errors['fullName'] = 'Enter your full name (at least 3 characters).';
    if (registering && !confirmPassword) errors['confirmPassword'] = 'Confirm your password.';
    else if (registering && password !== confirmPassword) errors['confirmPassword'] = 'Passwords do not match. Type the same password again.';
    this.fieldErrors.set(errors);
    if (Object.keys(errors).length) {
      this.error.set(Object.values(errors)[0]);
      return;
    }

    const credentials = { email: cleanEmail, password };
    const body = registering
      ? { ...credentials, fullName: name, confirmPassword, timezone: 'Africa/Addis_Ababa' }
      : credentials;

    const url = registering ? '/api/auth/register' : '/api/auth/login';

    this.submitting.set(true);

    this.http.post<AuthResponse>(url, body)
      .pipe(finalize(() => this.submitting.set(false)))
      .subscribe({
        next: session => {
          try {
            sessionStorage.setItem(sessionKey, JSON.stringify(session));
          } catch {
            this.error.set('You are signed in. This browser could not save the session for refresh.');
          }

          this.session.set(session);
        },
        error: (response: HttpErrorResponse) => {
          if (registering && response.status === 409) {
            this.error.set('An account with this email already exists.');
          } else if (!registering && response.status === 401) {
            this.error.set('Email or password is incorrect.');
          } else if (response.error?.message) {
            this.error.set(response.error.message);
          } else if (response.status === 0) {
            this.error.set('Cannot reach the server. Check the backend is running, then try again.');
          } else if (response.status >= 500) {
            this.error.set('Server error. Please try again in a moment.');
          } else {
            this.error.set('The request failed. Check your details and try again.');
          }
        },
      });
  }

  updateProfileName(fullName: string): void {
    const current = this.session();
    if (!current) return;
    const updated = { ...current, user: { ...current.user, fullName } };
    this.session.set(updated);
    try { sessionStorage.setItem(sessionKey, JSON.stringify(updated)); } catch { /* ignore */ }
  }

  signOut(): void {
    try {
      sessionStorage.removeItem(sessionKey);
    } catch {
      this.error.set('Could not clear the saved session. Try signing out again.');
      return;
    }

    this.session.set(null);
    this.registering.set(false);
    this.error.set('');
  }
}