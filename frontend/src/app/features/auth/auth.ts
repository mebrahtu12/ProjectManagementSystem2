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

  constructor() {
    afterNextRender(() => {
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

    if (registering && name.length < 3) {
      this.error.set('Enter a full name with at least 3 characters.');
      return;
    }

    if (registering && password !== confirmPassword) {
      this.error.set('The passwords must match.');
      return;
    }

    const credentials = { email: email.trim(), password };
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
          } else if (response.status === 400) {
            this.error.set('Check the form details and try again.');
          } else {
            this.error.set('The request failed. Check that the API and Angular proxy are running.');
          }
        },
      });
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