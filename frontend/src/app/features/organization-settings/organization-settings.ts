import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, output, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface Organization {
  id: string;
  name: string;
  slug: string;
  plan: string;
  status: string;
  createdAt?: string;
}
interface UserProfile {
  id: string;
  fullName: string;
  email: string;
  avatarUrl?: string | null;
  timezone: string;
  status: string;
  createdAt: string;
}

@Component({
  selector: 'app-organization-settings',
  standalone: true,
  templateUrl: './organization-settings.html',
  styleUrl: './organization-settings.css',
})
export class OrganizationSettings implements OnInit {
  private readonly http = inject(HttpClient);
  readonly organizationId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly organizationRole = input<'Owner' | 'Admin' | 'Member'>('Member');

  get canEditOrganization(): boolean {
    return this.organizationRole() === 'Owner';
  }
  readonly organization = signal<Organization | null>(null);
  readonly profile = signal<UserProfile | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly editing = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  readonly close = output<void>();

  closeSettings(): void {
    this.close.emit();
  }
  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  async ngOnInit(): Promise<void> {
    await this.load();
  }

  async load(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      const [organization, profile] = await Promise.all([
        firstValueFrom(
          this.http.get<Organization>(`/api/organizations/${this.organizationId()}`, this.options),
        ),
        firstValueFrom(this.http.get<UserProfile>('/api/users/me', this.options)),
      ]);
      this.organization.set(organization);
      this.profile.set(profile);
    } catch (e) {
      this.handleError(e, 'Could not load organization settings or your profile.');
    } finally {
      this.loading.set(false);
    }
  }

  async saveOrganization(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;
    const data = new FormData(form);
    const body = {
      name: String(data.get('name') ?? '').trim(),
      slug: String(data.get('slug') ?? '')
        .trim()
        .toLowerCase(),
      plan: String(data.get('plan') ?? '').trim(),
      status: String(data.get('status') ?? '').trim(),
    };
    if (body.name.length < 2 || !/^[a-z0-9-]{2,50}$/.test(body.slug)) {
      this.error.set(
        'Enter a valid organization name and a slug using lowercase letters, numbers, or hyphens.',
      );
      return;
    }
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      const updated = await firstValueFrom(
        this.http.put<Organization>(
          `/api/organizations/${this.organizationId()}`,
          body,
          this.options,
        ),
      );
      this.organization.set(updated);
      this.editing.set(false);
      this.notice.set('Organization settings saved.');
    } catch (e) {
      this.handleError(e, 'Could not update organization settings.');
    } finally {
      this.saving.set(false);
    }
  }

  private handleError(error: unknown, fallback: string): void {
    const status = error instanceof HttpErrorResponse ? error.status : 0;
    if (status === 401)
      this.error.set('Your session has expired or is no longer valid. Please sign in again.');
    else if (status === 403)
      this.error.set(
        'You can view this information, but your account is not allowed to make this change.',
      );
    else if (status === 404) this.error.set('The organization or user profile could not be found.');
    else if (status === 409)
      this.error.set('That organization slug is already in use. Choose another.');
    else this.error.set(fallback);
  }
}
