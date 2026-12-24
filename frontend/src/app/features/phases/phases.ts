import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface ProjectPhase {
  id: string;
  name: string;
  description?: string;
  startDate: string;
  endDate: string;
  sortOrder: number;
}

@Component({
  selector: 'app-phases',
  templateUrl: './phases.html',
  styleUrl: './phases.css',
  host: { '[class.readonly]': '!canManage()' },
})
export class Phases implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly projectStartDate = input.required<string>();
  readonly projectDueDate = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);

  readonly phases = signal<ProjectPhase[]>([]);
  readonly phaseTasks = signal<{ id: string; title: string; phaseId: string; approvalStage?: string }[]>([]);
  readonly loading = signal(true);
  readonly loadFailed = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly editingPhase = signal<ProjectPhase | null>(null);
  readonly error = signal('');
  readonly notice = signal('');

  private get url(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}/phases`;
  }

  private get options() {
    return {
      headers: { Authorization: `Bearer ${this.accessToken()}` },
    };
  }

  ngOnInit(): void {
    void this.loadPhases();
  }

  async loadPhases(): Promise<void> {
    this.loading.set(true);
    this.loadFailed.set(false);
    this.error.set('');

    try {
      const phases = await firstValueFrom(
        this.http.get<ProjectPhase[]>(this.url, this.options),
      );
      this.phases.set(phases);
      try {
        const tasks = await firstValueFrom(this.http.get<{ id: string; title: string; phaseId: string; approvalStage?: string }[]>(`/api/organizations/${this.organizationId()}/projects/${this.projectId()}/tasks`, this.options));
        this.phaseTasks.set(tasks);
      } catch { this.phaseTasks.set([]); }
    } catch (error) {
      this.loadFailed.set(true);
      this.error.set(this.requestError(error, 'Could not load phases.'));
    } finally {
      this.loading.set(false);
    }
  }

  tasksForPhase(phaseId: string) {
    return this.phaseTasks().filter((task) => task.phaseId === phaseId);
  }

  openPhaseForm(phase: ProjectPhase | null = null): void {
    this.editingPhase.set(phase);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  closePhaseForm(): void {
    this.showForm.set(false);
    this.editingPhase.set(null);
    this.error.set('');
  }

  async savePhase(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;

    this.error.set('');
    this.notice.set('');

    const editing = this.editingPhase();
    const fields = new FormData(form);
    const name = String(fields.get('name') ?? '').trim();
    const startDate = String(fields.get('startDate') ?? '');
    const endDate = String(fields.get('endDate') ?? '');

    if (name.length < 2 || name.length > 100) {
      this.error.set('Enter a phase name between 2 and 100 characters.');
      return;
    }

    if (!startDate || !endDate || startDate > endDate ||
        startDate < this.projectStartDate() || endDate > this.projectDueDate()) {
      this.error.set('Choose a start and end date within the project dates. The end date must be on or after the start date.');
      return;
    }

    const sortOrder = editing?.sortOrder
      ?? (Math.max(0, ...this.phases().map(phase => phase.sortOrder)) + 1);
    const description = String(fields.get('description') ?? '').trim();
    const body = { name, description, startDate, endDate, sortOrder };

    this.saving.set(true);

    try {
      const request = editing
        ? this.http.put<ProjectPhase>(`${this.url}/${editing.id}`, body, this.options)
        : this.http.post<ProjectPhase>(this.url, body, this.options);

      const saved = await firstValueFrom(request);

      this.phases.update(phases =>
        editing
          ? phases.map(phase => phase.id === saved.id ? saved : phase)
          : [...phases, saved],
      );

      this.closePhaseForm();
      this.notice.set(`${saved.name} was ${editing ? 'updated' : 'created'}.`);
    } catch (error) {
      const message = editing ? 'Could not update the phase.' : 'Could not create the phase.';
      this.error.set(this.requestError(error, message));
    } finally {
      this.saving.set(false);
    }
  }
  async deletePhase(phase: ProjectPhase): Promise<void> {
  if (this.loading() || this.saving() || this.showForm()) return;

  if (!window.confirm(`Delete "${phase.name}"? This cannot be undone.`)) return;

  this.error.set('');
  this.notice.set('');
  this.saving.set(true);

  try {
    await firstValueFrom(
      this.http.delete<void>(`${this.url}/${phase.id}`, this.options),
    );

    this.phases.update(phases => phases.filter(item => item.id !== phase.id));
    this.notice.set(`${phase.name} was deleted.`);
  } catch (error) {
    this.error.set(this.requestError(error, 'Could not delete the phase.'));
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