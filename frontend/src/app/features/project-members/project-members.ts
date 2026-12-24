import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface ProjectMember {
  id: string;
  projectId: string;
  userId: string;
  fullName: string;
  email: string;
  role: string;
  joinedAt: string;
}

@Component({
  selector: 'app-project-members',
  templateUrl: './project-members.html',
  styleUrl: './project-members.css',
})
export class ProjectMembers implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManageMembers = input(false);
  readonly canAssignProjectManager = input(false);

  readonly members = signal<ProjectMember[]>([]);
  readonly loading = signal(true);
  readonly loadFailed = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly editingMember = signal<ProjectMember | null>(null);
  readonly error = signal('');
  readonly notice = signal('');

  private get url(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}/members`;
  }

  private get options() {
    return {
      headers: {
        Authorization: `Bearer ${this.accessToken()}`,
      },
    };
  }

  ngOnInit(): void {
    void this.loadMembers();
  }

  async loadMembers(): Promise<void> {
    this.loading.set(true);
    this.loadFailed.set(false);
    this.error.set('');

    try {
      const members = await firstValueFrom(
        this.http.get<ProjectMember[]>(this.url, this.options),
      );
      this.members.set(members);
    } catch (error) {
      this.loadFailed.set(true);
      this.error.set(this.requestError(error, 'Could not load project members.'));
    } finally {
      this.loading.set(false);
    }
  }

  openAddForm(): void {
    this.editingMember.set(null);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  openEditForm(member: ProjectMember): void {
    this.editingMember.set(member);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.editingMember.set(null);
    this.error.set('');
  }

  async saveMember(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving() || !this.canManageMembers()) return;

    const fields = new FormData(form);
    const role = String(fields.get('role') ?? 'Member');
    const editing = this.editingMember();

    if (!['ProjectManager', 'TeamLead', 'Member'].includes(role)) {
      this.error.set('Select a valid project role.');
      return;
    }

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      if (editing) {
        const updated = await firstValueFrom(
          this.http.put<ProjectMember>(
            `${this.url}/${editing.id}`,
            { role },
            this.options,
          ),
        );
        this.members.update((items) =>
          items.map((item) => (item.id === updated.id ? updated : item)),
        );
        this.notice.set(`${updated.fullName || updated.email} was updated.`);
      } else {
        const email = String(fields.get('email') ?? '').trim().toLowerCase();
        if (!email) {
          this.error.set('Enter the member email.');
          return;
        }
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
          this.error.set('Enter a valid email address, for example name@company.com.');
          return;
        }

        const created = await firstValueFrom(
          this.http.post<ProjectMember>(this.url, { email, role }, this.options),
        );
        this.members.update((items) => [...items, created]);
        this.notice.set(`${created.fullName || created.email} was added.`);
      }

      this.closeForm();
    } catch (error) {
      this.error.set(
        this.requestError(
          error,
          editing ? 'Could not update the member.' : 'Could not add the member.',
        ),
      );
    } finally {
      this.saving.set(false);
    }
  }

  async removeMember(member: ProjectMember): Promise<void> {
    if (this.saving() || !this.canManageMembers()) return;
    if (!window.confirm(`Remove "${member.fullName || member.email}" from this project?`)) {
      return;
    }

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(
        this.http.delete<void>(`${this.url}/${member.id}`, this.options),
      );
      this.members.update((items) => items.filter((item) => item.id !== member.id));
      this.notice.set(`${member.fullName || member.email} was removed.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not remove the member.'));
    } finally {
      this.saving.set(false);
    }
  }

  private requestError(error: unknown, fallback: string): string {
    if (!(error instanceof HttpErrorResponse)) return fallback;
    if (error.status === 401) return 'Please sign out and sign in again.';
    if (error.status === 403) return 'Your account lacks permission for this action.';
    if (typeof error.error?.message === 'string') return error.error.message;
    return error.status ? `${fallback} The API returned HTTP ${error.status}.` : fallback;
  }
}
