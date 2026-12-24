import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface Baseline {
  id: string;
  name: string;
  capturedAt: string;
}

interface BaselineItem {
  id: string;
  taskId: string;
  plannedStart: string;
  plannedEnd: string;
  plannedEffort: number;
}

@Component({
  selector: 'app-baselines',
  imports: [DatePipe],
  templateUrl: './baselines.html',
  styleUrl: './baselines.css',
  host: { '[class.readonly]': '!canManage()' },
})
export class Baselines implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);

  readonly baselines = signal<Baseline[]>([]);
  readonly selected = signal<Baseline | null>(null);
  readonly items = signal<BaselineItem[]>([]);
  readonly loading = signal(true);
  readonly loadFailed = signal(false);
  readonly itemsLoading = signal(false);
  readonly itemsFailed = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly editingBaseline = signal<Baseline | null>(null);

  openForm(baseline: Baseline | null = null): void {
    this.editingBaseline.set(baseline);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.editingBaseline.set(null);
    this.error.set('');
  }
  readonly error = signal('');
  readonly notice = signal('');

  private get url(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}/baselines`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  ngOnInit(): void {
    void this.loadBaselines();
  }

  async loadBaselines(): Promise<void> {
    this.loading.set(true);
    this.loadFailed.set(false);
    this.error.set('');

    try {
      const baselines = await firstValueFrom(this.http.get<Baseline[]>(this.url, this.options));
      this.baselines.set(baselines);
    } catch (error) {
      this.loadFailed.set(true);
      this.error.set(this.requestError(error, 'Could not load baselines.'));
    } finally {
      this.loading.set(false);
    }
  }

  async saveBaseline(event: Event, name: string): Promise<void> {
    event.preventDefault();
    if (this.saving() || this.itemsLoading() || !this.showForm()) return;

    this.error.set('');
    this.notice.set('');

    const title = name.trim();
    if (title.length < 2 || title.length > 100) {
      this.error.set('Enter a baseline name between 2 and 100 characters.');
      return;
    }

    const editing = this.editingBaseline();
    const body = { name: title };
    this.saving.set(true);

    try {
      const request = editing
        ? this.http.put<Baseline>(`${this.url}/${editing.id}`, body, this.options)
        : this.http.post<Baseline>(this.url, body, this.options);

      const saved = await firstValueFrom(request);

      this.baselines.update((items) =>
        editing ? items.map((item) => (item.id === saved.id ? saved : item)) : [saved, ...items],
      );

      if (this.selected()?.id === saved.id) {
        this.selected.set(saved);
      }

      this.closeForm();
      this.notice.set(`${saved.name} was ${editing ? 'renamed' : 'captured'}.`);
    } catch (error) {
      const message = editing
        ? 'Could not rename the baseline.'
        : 'Could not capture the baseline.';
      this.error.set(this.requestError(error, message));
    } finally {
      this.saving.set(false);
    }
  }
  async deleteBaseline(baseline: Baseline): Promise<void> {
    if (this.loading() || this.itemsLoading() || this.saving() || this.showForm()) {
      return;
    }

    if (!window.confirm(`Delete "${baseline.name}" and its saved items?`)) return;

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(this.http.delete<void>(`${this.url}/${baseline.id}`, this.options));

      this.baselines.update((items) => items.filter((item) => item.id !== baseline.id));

      if (this.selected()?.id === baseline.id) {
        this.selected.set(null);
        this.items.set([]);
        this.itemsFailed.set(false);
      }

      this.notice.set(`${baseline.name} was deleted.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not delete the baseline.'));
    } finally {
      this.saving.set(false);
    }
  }
  async openBaseline(baseline: Baseline): Promise<void> {
    if (this.itemsLoading() || this.saving() || this.showForm()) return;

    this.selected.set(baseline);
    this.items.set([]);
    this.itemsLoading.set(true);
    this.itemsFailed.set(false);
    this.error.set('');

    try {
      const items = await firstValueFrom(
        this.http.get<BaselineItem[]>(`${this.url}/${baseline.id}/items`, this.options),
      );
      this.items.set(items);
    } catch (error) {
      this.itemsFailed.set(true);
      this.error.set(this.requestError(error, 'Could not load the saved items.'));
    } finally {
      this.itemsLoading.set(false);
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
