import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, output, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

export type SettingsTab =
  | 'profile' | 'security' | 'notification-preferences' | 'preferences'
  | 'organization-profile' | 'workspace-defaults' | 'project-defaults'
  | 'danger-zone' | 'leave-workspace' | 'help';

interface Organization { id: string; name: string; slug: string; plan: string; status: string; createdAt?: string; }
interface UserProfile { id: string; fullName: string; email: string; avatarUrl?: string | null; timezone: string; status: string; createdAt: string; }
interface Security { email: string; status: string; passwordChangedAt?: string | null; sessionVersion: number; }
interface NotificationPreferences { approvalRequests: boolean; sentBack: boolean; confirmed: boolean; }
interface PersonalPreferences { defaultLandingPage: string; dateFormat: string; timeFormat: string; }
interface WorkspaceDefaults { timezone: string; weekStart: string; workingDays: string; defaultSprintLengthDays: number; canEdit: boolean; }
interface ProjectDefaults { defaultTaskStatuses: string; defaultTaskPriorities: string; defaultLabels: string; canEdit: boolean; }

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
  readonly settingsTab = input<SettingsTab>('profile');

  readonly organization = signal<Organization | null>(null);
  readonly profile = signal<UserProfile | null>(null);
  readonly security = signal<Security | null>(null);
  readonly notificationPreferences = signal<NotificationPreferences | null>(null);
  readonly preferences = signal<PersonalPreferences | null>(null);
  readonly workspaceDefaults = signal<WorkspaceDefaults | null>(null);
  readonly projectDefaults = signal<ProjectDefaults | null>(null);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly editing = signal(false);
  readonly error = signal('');
  readonly notice = signal('');

  readonly close = output<void>();
  readonly profileChanged = output<string>();
  readonly organizationChanged = output<Organization>();
  readonly workspaceLeft = output<void>();
  readonly sessionRevoked = output<void>();

  get canEditOrganization(): boolean { return this.organizationRole() === 'Owner'; }
  get canManageDefaults(): boolean { return this.organizationRole() === 'Owner' || this.organizationRole() === 'Admin'; }
  get isOwner(): boolean { return this.organizationRole() === 'Owner'; }

  private get options() { return { headers: { Authorization: `Bearer ${this.accessToken()}` } }; }
  private orgUrl(path: string): string { return `/api/organizations/${this.organizationId()}/settings/${path}`; }

  async ngOnInit(): Promise<void> { await this.load(); }

  async load(): Promise<void> {
    this.loading.set(true); this.error.set('');
    try {
      const [organization, profile, security, notifications, preferences, workspace, project] = await Promise.all([
        firstValueFrom(this.http.get<Organization>(`/api/organizations/${this.organizationId()}`, this.options)),
        firstValueFrom(this.http.get<UserProfile>('/api/users/me', this.options)),
        firstValueFrom(this.http.get<Security>('/api/settings/security', this.options)),
        firstValueFrom(this.http.get<NotificationPreferences>('/api/settings/notification-preferences', this.options)),
        firstValueFrom(this.http.get<PersonalPreferences>('/api/settings/preferences', this.options)),
        firstValueFrom(this.http.get<WorkspaceDefaults>(this.orgUrl('workspace-defaults'), this.options)),
        firstValueFrom(this.http.get<ProjectDefaults>(this.orgUrl('project-defaults'), this.options)),
      ]);
      this.organization.set(organization); this.profile.set(profile); this.security.set(security);
      this.notificationPreferences.set(notifications); this.preferences.set(preferences);
      this.workspaceDefaults.set(workspace); this.projectDefaults.set(project);
    } catch (e) { this.handleError(e, 'Could not load Settings. Check the backend and database migration, then refresh.'); }
    finally { this.loading.set(false); }
  }

  private async run(action: () => Promise<void>, fallback: string): Promise<boolean> {
    if (this.saving()) return false;
    this.saving.set(true); this.error.set(''); this.notice.set('');
    try { await action(); return true; }
    catch (e) { this.handleError(e, fallback); return false; }
    finally { this.saving.set(false); }
  }

  async saveProfile(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    await this.run(async () => {
      const updated = await firstValueFrom(this.http.put<UserProfile>('/api/settings/profile', {
        fullName: String(data.get('fullName') ?? '').trim(),
        avatarUrl: String(data.get('avatarUrl') ?? '').trim() || null,
        timezone: String(data.get('timezone') ?? '').trim(),
      }, this.options));
      this.profile.set(updated); this.profileChanged.emit(updated.fullName);
      this.notice.set('Profile saved.');
    }, 'Could not save your profile.');
  }

  async changePassword(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    const ok = await this.run(async () => {
      await firstValueFrom(this.http.post('/api/settings/security/change-password', {
        currentPassword: String(data.get('currentPassword') ?? ''),
        newPassword: String(data.get('newPassword') ?? ''),
        confirmPassword: String(data.get('confirmPassword') ?? ''),
      }, this.options));
    }, 'Could not change your password.');
    if (ok) this.sessionRevoked.emit();
  }

  async revokeSessions(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    const ok = await this.run(async () => {
      await firstValueFrom(this.http.post('/api/settings/security/revoke-sessions', {
        confirmation: String(data.get('confirmation') ?? ''),
        currentPassword: String(data.get('currentPassword') ?? ''),
      }, this.options));
    }, 'Could not revoke sessions.');
    if (ok) this.sessionRevoked.emit();
  }

  async saveNotifications(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    await this.run(async () => {
      const updated = await firstValueFrom(this.http.put<NotificationPreferences>(
        '/api/settings/notification-preferences', {
          approvalRequests: data.get('approvalRequests') === 'on',
          sentBack: data.get('sentBack') === 'on',
          confirmed: data.get('confirmed') === 'on',
        }, this.options));
      this.notificationPreferences.set(updated); this.notice.set('Notification preferences saved.');
    }, 'Could not save notification preferences.');
  }

  async savePreferences(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    await this.run(async () => {
      const updated = await firstValueFrom(this.http.put<PersonalPreferences>('/api/settings/preferences', {
        defaultLandingPage: String(data.get('defaultLandingPage') ?? 'Projects'),
        dateFormat: String(data.get('dateFormat') ?? 'yyyy-MM-dd'),
        timeFormat: String(data.get('timeFormat') ?? '24h'),
      }, this.options));
      this.preferences.set(updated); this.notice.set('Preferences saved. Landing page applies next time you open the organization.');
    }, 'Could not save preferences.');
  }

  async saveOrganization(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    const body = {
      name: String(data.get('name') ?? '').trim(),
      slug: String(data.get('slug') ?? '').trim().toLowerCase(),
      plan: String(data.get('plan') ?? '').trim(),
      status: this.organization()?.status ?? 'Active',
    };
    if (body.name.length < 2 || !/^[a-z0-9-]{2,50}$/.test(body.slug)) {
      this.error.set('Enter a valid organization name and slug.'); return;
    }
    await this.run(async () => {
      const updated = await firstValueFrom(this.http.put<Organization>(
        `/api/organizations/${this.organizationId()}`, body, this.options));
      this.organization.set(updated); this.organizationChanged.emit(updated);
      this.editing.set(false); this.notice.set('Organization profile saved.');
    }, 'Could not update organization profile.');
  }

  async saveWorkspaceDefaults(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    await this.run(async () => {
      const updated = await firstValueFrom(this.http.put<WorkspaceDefaults>(this.orgUrl('workspace-defaults'), {
        timezone: String(data.get('timezone') ?? '').trim(),
        weekStart: String(data.get('weekStart') ?? 'Monday'),
        workingDays: String(data.get('workingDays') ?? '').trim(),
        defaultSprintLengthDays: Number(data.get('defaultSprintLengthDays') ?? 14),
        canEdit: true,
      }, this.options));
      this.workspaceDefaults.set(updated); this.notice.set('Workspace defaults saved.');
    }, 'Could not save workspace defaults.');
  }

  async saveProjectDefaults(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    await this.run(async () => {
      const updated = await firstValueFrom(this.http.put<ProjectDefaults>(this.orgUrl('project-defaults'), {
        defaultTaskStatuses: String(data.get('defaultTaskStatuses') ?? ''),
        defaultTaskPriorities: String(data.get('defaultTaskPriorities') ?? ''),
        defaultLabels: String(data.get('defaultLabels') ?? ''),
        canEdit: true,
      }, this.options));
      this.projectDefaults.set(updated);
      this.notice.set('Project defaults saved. They apply to newly created projects.');
    }, 'Could not save project defaults.');
  }

  async exportOrganization(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const formData = new FormData(form);
    await this.run(async () => {
      const data = await firstValueFrom(this.http.post<unknown>(this.orgUrl('export'), {
        confirmation: String(formData.get('confirmation') ?? ''),
        currentPassword: String(formData.get('currentPassword') ?? ''),
      }, this.options));
      const blob = new Blob([JSON.stringify(data, null, 2)], { type: 'application/json' });
      const url = URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `${this.organization()?.slug ?? 'organization'}-export.json`;
      link.click(); URL.revokeObjectURL(url);
      this.notice.set('Organization export downloaded.');
    }, 'Could not export organization data.');
  }

  async dangerAction(event: Event, form: HTMLFormElement, action: 'deactivate' | 'delete' | 'leave'): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    const body = {
      confirmation: String(data.get('confirmation') ?? ''),
      currentPassword: String(data.get('currentPassword') ?? ''),
    };
    const ok = await this.run(async () => {
      if (action === 'delete') {
        await firstValueFrom(this.http.request('delete',
          `/api/organizations/${this.organizationId()}/settings`, { ...this.options, body }));
      } else {
        await firstValueFrom(this.http.post(this.orgUrl(action), body, this.options));
      }
    }, 'Could not complete this action. Check the organization name and your password.');
    if (ok) this.workspaceLeft.emit();
  }

  async reactivate(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault(); const data = new FormData(form);
    await this.run(async () => {
      await firstValueFrom(this.http.post(this.orgUrl('reactivate'), {
        confirmation: String(data.get('confirmation') ?? ''),
        currentPassword: String(data.get('currentPassword') ?? ''),
      }, this.options));
      const org = this.organization();
      if (org) { const updated = { ...org, status: 'Active' }; this.organization.set(updated); this.organizationChanged.emit(updated); }
      this.notice.set('Organization reactivated.');
    }, 'Could not reactivate the organization.');
  }

  formatDateTime(value?: string | null): string {
    if (!value) return 'Not changed yet';
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) return value;
    const pad = (n: number) => String(n).padStart(2, '0');
    const months = ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];
    const format = this.preferences()?.dateFormat ?? 'yyyy-MM-dd';
    const day = format === 'dd/MM/yyyy' ? `${pad(date.getDate())}/${pad(date.getMonth()+1)}/${date.getFullYear()}`
      : format === 'MM/dd/yyyy' ? `${pad(date.getMonth()+1)}/${pad(date.getDate())}/${date.getFullYear()}`
      : format === 'dd MMM yyyy' ? `${pad(date.getDate())} ${months[date.getMonth()]} ${date.getFullYear()}`
      : `${date.getFullYear()}-${pad(date.getMonth()+1)}-${pad(date.getDate())}`;
    const time = this.preferences()?.timeFormat === '12h'
      ? `${date.getHours() % 12 || 12}:${pad(date.getMinutes())} ${date.getHours() >= 12 ? 'PM' : 'AM'}`
      : `${pad(date.getHours())}:${pad(date.getMinutes())}`;
    return `${day} ${time}`;
  }

  private handleError(error: unknown, fallback: string): void {
    const e = error as HttpErrorResponse;
    const message = (e?.error as { message?: string } | undefined)?.message;
    if (message) { this.error.set(message); return; }
    if (e?.status === 401) this.error.set('Your session has expired. Sign in again.');
    else if (e?.status === 403) this.error.set('Your role is not allowed to make this change.');
    else if (e?.status === 404) this.error.set('The requested settings record could not be found.');
    else this.error.set(fallback);
  }
}
