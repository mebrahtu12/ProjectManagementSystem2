
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { output } from '@angular/core';

interface ProjectMember {
  id: string;
  userId: string;
  fullName: string;
  email: string;
}

interface Watcher {
  id: string;
  taskId: string;
  userId: string;
}

@Component({
  selector: 'app-task-watchers',
  templateUrl: './task-watchers.html',
  styleUrl: './task-watchers.css',
})
export class TaskWatchers implements OnInit {

    readonly closed = output<void>();

  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly taskId = input.required<string>();
  readonly accessToken = input.required<string>();

  readonly members = signal<ProjectMember[]>([]);
  readonly watchers = signal<Watcher[]>([]);

  readonly loading = signal(false);
  readonly loaded = signal(false);
  readonly saving = signal(false);
  readonly error = signal('');


  readonly availableMembers = computed(() => {

    const watchingUserIds = new Set(
      this.watchers().map((watcher) => watcher.userId),
    );

    return this.members().filter(
      (member) => !watchingUserIds.has(member.userId),
    );

  });

  private get projectUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }

  private get url(): string {
    return `${this.projectUrl}/tasks/${this.taskId()}/watchers`;
  }

  private get options() {
    return {
      headers: {
        Authorization: `Bearer ${this.accessToken()}`,
      },
    };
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

      const [members, watchers] = await Promise.all([

        firstValueFrom(
          this.http.get<ProjectMember[]>(
            `${this.projectUrl}/members`,
            this.options,
          ),
        ),

        firstValueFrom(
          this.http.get<Watcher[]>(
            this.url,
            this.options,
          ),
        ),

      ]);

      this.members.set(members);
      this.watchers.set(watchers);
      this.loaded.set(true);

    } catch (error) {

      this.error.set(
        this.requestError(error, 'Could not load task watchers.'),
      );

    } finally {

      this.loading.set(false);

    }

  }

  memberName(userId: string): string {

    const member = this.members().find(
      (item) => item.userId === userId,
    );

    return member?.fullName || member?.email || 'Member unavailable';

  }

  memberInitials(name: string): string {

    return name
      .trim()
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((part) => part.charAt(0).toUpperCase())
      .join('');

  }

  async add(userId: string): Promise<void> {

    if (
      !this.loaded() ||
      this.saving() ||
      !this.availableMembers().some(
        (member) => member.userId === userId,
      )
    ) {
      return;
    }

    this.error.set('');
    this.saving.set(true);

    try {

      const saved = await firstValueFrom(
        this.http.post<Watcher>(
          this.url,
          { userId },
          this.options,
        ),
      );

      this.watchers.update(
        (items) => [...items, saved],
      );

    } catch (error) {

      this.error.set(
        this.requestError(error, 'Could not add the watcher.'),
      );

    } finally {

      this.saving.set(false);

    }

  }

  async remove(watcher: Watcher): Promise<void> {

    if (!this.loaded() || this.saving()) return;

    this.error.set('');
    this.saving.set(true);

    try {

      await firstValueFrom(
        this.http.delete<void>(
          `${this.url}/${watcher.userId}`,
          this.options,
        ),
      );

      this.watchers.update(
        (items) =>
          items.filter(
            (item) => item.userId !== watcher.userId,
          ),
      );

    } catch (error) {

      this.error.set(
        this.requestError(error, 'Could not remove the watcher.'),
      );

    } finally {

      this.saving.set(false);

    }

  }

  private requestError(error: unknown, fallback: string): string {

    if (!(error instanceof HttpErrorResponse)) {
      return fallback;
    }

    if (error.status === 401) {
      return 'Please sign out and sign in again.';
    }

    if (error.status === 403) {
      return 'Your account lacks permission for this action.';
    }

    if (typeof error.error?.message === 'string') {
      return error.error.message;
    }

    return error.status
      ? `${fallback} The API returned HTTP ${error.status}.`
      : fallback;

  }

}
