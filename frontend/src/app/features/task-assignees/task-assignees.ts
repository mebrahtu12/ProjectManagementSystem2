import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface ProjectMember {
  id: string;
  fullName: string;
  email: string;
}

interface Assignee {
  id: string;
  projectMemberId: string;
}

@Component({
  selector: 'app-task-assignees',
  templateUrl: './task-assignees.html',
  styleUrl: './task-assignees.css',
})
export class TaskAssignees implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly taskId = input.required<string>();

  // The token is supplied by the signed-in workspace.
  readonly accessToken = input.required<string>();

  readonly members = signal<ProjectMember[]>([]);
  readonly assignees = signal<Assignee[]>([]);
  readonly loading = signal(false);
  readonly loaded = signal(false);
  readonly saving = signal(false);
  readonly error = signal('');

  readonly availableMembers = computed(() => {
    const assigned = new Set(this.assignees().map((item) => item.projectMemberId));
    return this.members().filter((member) => !assigned.has(member.id));
  });

  private get projectUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }

  private get url(): string {
    return `${this.projectUrl}/tasks/${this.taskId()}/assignees`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  ngOnInit(): void {
    void this.load();
  }

  async load(): Promise<void> {
    if (this.loading() || this.saving()) return;

    this.loading.set(true);
    this.loaded.set(false);
    this.error.set('');

    try {
      const [members, assignees] = await Promise.all([
        firstValueFrom(this.http.get<ProjectMember[]>(`${this.projectUrl}/members`, this.options)),
        firstValueFrom(this.http.get<Assignee[]>(this.url, this.options)),
      ]);

      this.members.set(members);
      this.assignees.set(assignees);
      this.loaded.set(true);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load assignees.'));
    } finally {
      this.loading.set(false);
    }
  }

  memberName(projectMemberId: string): string {
    const member = this.members().find((item) => item.id === projectMemberId);
    return member?.fullName || member?.email || 'Project member unavailable';
  }

  async assign(event: Event, projectMemberId: string): Promise<void> {
    event.preventDefault();

    if (
      !this.loaded() ||
      this.saving() ||
      !this.availableMembers().some((member) => member.id === projectMemberId)
    ) {
      return;
    }

    this.error.set('');
    this.saving.set(true);

    try {
      const saved = await firstValueFrom(
        this.http.post<Assignee>(this.url, { projectMemberId }, this.options),
      );
      this.assignees.update((items) => [...items, saved]);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not assign the member.'));
    } finally {
      this.saving.set(false);
    }
  }

  async unassign(assignee: Assignee): Promise<void> {
    if (!this.loaded() || this.saving()) return;

    this.error.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(this.http.delete<void>(`${this.url}/${assignee.id}`, this.options));
      this.assignees.update((items) => items.filter((item) => item.id !== assignee.id));
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not remove the assignment.'));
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
