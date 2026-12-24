import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface SprintOption {
  id: string;
  name: string;
}

interface RetrospectiveFields {
  title: string;
  notes: string;
  heldAt: string;
  sprintId: string;
}

interface Retrospective extends RetrospectiveFields {
  id: string;
}

@Component({
  selector: 'app-retrospectives',
  templateUrl: './retrospectives.html',
  styleUrl: './retrospectives.css',
  host: {
    '[class.readonly]': '!canManage()',
    '[class.no-delete]': '!canDelete()',
  },
})
export class Retrospectives implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);
  readonly canDelete = input(false);

  readonly sprints = signal<SprintOption[]>([]);
  readonly reviews = signal<Retrospective[]>([]);
  readonly loading = signal(true);
  readonly loaded = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly editingReview = signal<Retrospective | null>(null);
  readonly error = signal('');
  readonly notice = signal('');

  private get projectUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  ngOnInit(): void {
    void this.load();
  }
  editReview(review: Retrospective): void {
    this.editingReview.set(review);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }
  async load(): Promise<void> {
    this.loading.set(true);
    this.loaded.set(false);
    this.error.set('');

    try {
      const [reviews, sprints] = await Promise.all([
        firstValueFrom(
          this.http.get<Retrospective[]>(`${this.projectUrl}/retrospectives`, this.options),
        ),
        firstValueFrom(this.http.get<SprintOption[]>(`${this.projectUrl}/sprints`, this.options)),
      ]);

      this.reviews.set(reviews);
      this.sprints.set(sprints);
      this.loaded.set(true);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load retrospectives.'));
    } finally {
      this.loading.set(false);
    }
  }

  async openForm(): Promise<void> {
    this.notice.set('');
    await this.load();

    if (!this.loaded()) return;

    if (!this.sprints().length) {
      this.error.set('Create a sprint for this project first, then try again.');
      return;
    }

    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.error.set('');
    this.editingReview.set(null);
  }

  sprintName(sprintId: string): string {
    return this.sprints().find((sprint) => sprint.id === sprintId)?.name ?? 'Sprint unavailable';
  }

  async saveRetrospective(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving() || this.loading() || !this.showForm()) return;

    this.error.set('');
    this.notice.set('');

    const editing = this.editingReview();
    const values = new FormData(form);
    const title = String(values.get('title') ?? '').trim();
    const notes = String(values.get('notes') ?? '').trim();
    const heldAt = String(values.get('heldAt') ?? '');
    const sprintId = String(values.get('sprintId') ?? '');

    if (title.length < 2 || title.length > 150) {
      this.error.set('Enter a title between 2 and 150 characters.');
      return;
    }

    if (!heldAt) {
      this.error.set('Choose the date the review was held.');
      return;
    }

    if (!editing && !this.sprints().some((sprint) => sprint.id === sprintId)) {
      this.error.set('Choose a sprint.');
      return;
    }

    const url = `${this.projectUrl}/retrospectives`;
    const body = { title, notes, heldAt };
    this.saving.set(true);

    try {
      const request = editing
        ? this.http.put<Retrospective>(`${url}/${editing.id}`, body, this.options)
        : this.http.post<Retrospective>(url, { ...body, sprintId }, this.options);

      const saved = await firstValueFrom(request);

      this.reviews.update((items) =>
        editing ? items.map((item) => (item.id === saved.id ? saved : item)) : [saved, ...items],
      );

      this.closeForm();
      this.notice.set(`${saved.title} was ${editing ? 'updated' : 'created'}.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not save the retrospective.'));
    } finally {
      this.saving.set(false);
    }
  }
  async deleteRetrospective(review: Retrospective): Promise<void> {
    if (this.loading() || this.saving() || this.showForm()) return;

    if (!window.confirm(`Delete "${review.title}"? This cannot be undone.`)) {
      return;
    }

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(
        this.http.delete<void>(`${this.projectUrl}/retrospectives/${review.id}`, this.options),
      );

      this.reviews.update((items) => items.filter((item) => item.id !== review.id));
      this.notice.set(`${review.title} was deleted.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not delete the retrospective.'));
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
