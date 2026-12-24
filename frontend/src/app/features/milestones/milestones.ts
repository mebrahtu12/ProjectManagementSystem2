import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface PhaseOption {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
}
interface Deliverable {
  id: string;
  name: string;
  dueDate: string;
  status: string;
}
interface Milestone {
  id: string;
  name: string;
  phaseId: string;
  dueDate: string;
  status: string;
}

@Component({
  selector: 'app-milestones',
  templateUrl: './milestones.html',
  styleUrl: './milestones.css',
  host: { '[class.readonly]': '!canManage()' },
})
export class Milestones implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);

  readonly phases = signal<PhaseOption[]>([]);
  readonly milestones = signal<Milestone[]>([]);
  readonly selectedPhase = signal<PhaseOption | null>(null);
  readonly loading = signal(false);
  readonly loaded = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly editingMilestone = signal<Milestone | null>(null);
  readonly milestoneStatuses = ['Planned', 'InProgress', 'Completed', 'Blocked'];
  readonly error = signal('');
  readonly notice = signal('');
  readonly deliverableMilestoneId = signal<string | null>(null);
  readonly deliverables = signal<Deliverable[]>([]);
  readonly editingDeliverable = signal<Deliverable | null>(null);
  readonly deliverableStatuses = ['Pending', 'InProgress', 'Completed', 'Blocked'];

  startDeliverableEdit(item: Deliverable): void {
    this.error.set('');
    this.notice.set('');
    this.editingDeliverable.set(item);
  }

  cancelDeliverableEdit(): void {
    this.editingDeliverable.set(null);
    this.error.set('');
  }
  readonly deliverablesLoading = signal(false);
  readonly deliverablesLoaded = signal(false);
  private get projectUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  ngOnInit(): void {
    void this.load();
  }

  async load(): Promise<void> {
    this.loading.set(true);
    this.error.set('');

    try {
      const [phases, milestones] = await Promise.all([
        firstValueFrom(this.http.get<PhaseOption[]>(`${this.projectUrl}/phases`, this.options)),
        firstValueFrom(this.http.get<Milestone[]>(`${this.projectUrl}/milestones`, this.options)),
      ]);

      this.phases.set(phases);
      this.milestones.set(milestones);
      this.loaded.set(true);
    } catch (error) {
      this.loaded.set(false);
      this.error.set(this.requestError(error, 'Could not load milestones.'));
    } finally {
      this.loading.set(false);
    }
  }

  async openForm(milestone: Milestone | null = null): Promise<void> {
    if (this.loading() || this.saving() || this.showForm()) return;

    this.notice.set('');

    // Refresh the phase options before opening either form.
    await this.load();
    if (!this.loaded()) return;

    const phase = milestone
      ? this.phases().find((item) => item.id === milestone.phaseId)
      : this.phases()[0];

    if (!phase) {
      this.error.set(
        milestone
          ? 'The phase for this milestone could not be found.'
          : 'Create a phase above before adding a milestone.',
      );
      return;
    }

    this.editingMilestone.set(milestone);
    this.selectedPhase.set(phase);
    this.showForm.set(true);
  }

  choosePhase(phaseId: string): void {
    this.selectedPhase.set(this.phases().find((phase) => phase.id === phaseId) ?? null);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.selectedPhase.set(null);
    this.error.set('');
    this.editingMilestone.set(null);
  }

  phaseName(phaseId: string): string {
    return this.phases().find((phase) => phase.id === phaseId)?.name ?? 'Phase unavailable';
  }

  async saveMilestone(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;

    this.error.set('');
    this.notice.set('');

    const editing = this.editingMilestone();
    const phase = this.selectedPhase();
    const fields = new FormData(form);
    const name = String(fields.get('name') ?? '').trim();
    const dueDate = String(fields.get('dueDate') ?? '');
    const status = editing ? String(fields.get('status') ?? '') : 'Planned';

    if (name.length < 2 || name.length > 100) {
      this.error.set('Enter a milestone name between 2 and 100 characters.');
      return;
    }

    if (!phase || !dueDate || dueDate < phase.startDate || dueDate > phase.endDate) {
      this.error.set('Choose a due date within the selected phase dates.');
      return;
    }

    if (!this.milestoneStatuses.includes(status)) {
      this.error.set('Select a valid milestone status.');
      return;
    }

    const url = `${this.projectUrl}/milestones`;
    const body = { name, phaseId: phase.id, dueDate, status };
    this.saving.set(true);

    try {
      const request = editing
        ? this.http.put<Milestone>(`${url}/${editing.id}`, body, this.options)
        : this.http.post<Milestone>(url, body, this.options);

      const saved = await firstValueFrom(request);

      this.milestones.update((items) => {
        const updated = editing
          ? items.map((item) => (item.id === saved.id ? saved : item))
          : [...items, saved];

        return updated.sort((a, b) => a.dueDate.localeCompare(b.dueDate));
      });

      this.closeForm();
      this.notice.set(`${saved.name} was ${editing ? 'updated' : 'created'}.`);
    } catch (error) {
      const message = editing
        ? 'Could not update the milestone.'
        : 'Could not create the milestone.';

      this.error.set(this.requestError(error, message));
    } finally {
      this.saving.set(false);
    }
  }
  async deleteMilestone(milestone: Milestone): Promise<void> {
    if (this.loading() || this.saving() || this.showForm()) return;

    const confirmed = window.confirm(
      `Delete "${milestone.name}"? This cannot be undone.`,
    );
    if (!confirmed) return;

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(
        this.http.delete<void>(`${this.projectUrl}/milestones/${milestone.id}`, this.options),
      );

      this.milestones.update((items) => items.filter((item) => item.id !== milestone.id));
      if (this.deliverableMilestoneId() === milestone.id) {
        this.deliverableMilestoneId.set(null);
        this.deliverables.set([]);
      }
      this.notice.set(`${milestone.name} was deleted.`);
    } catch (error) {
      const message = this.requestError(error, 'Could not delete the milestone.');
      const blocked =
        error instanceof HttpErrorResponse &&
        (error.status === 409 || error.status === 500);
      this.error.set(
        blocked && !/deliverable|task|archived|completed/i.test(message)
          ? `"${milestone.name}" cannot be deleted yet because tasks or deliverables still use it. Move or delete them first, then delete the milestone.`
          : message,
      );
    } finally {
      this.saving.set(false);
    }
  }
  phaseStartDate(phaseId: string): string {
    return this.phases().find((phase) => phase.id === phaseId)?.startDate ?? '';
  }

  private deliverablesUrl(milestoneId: string): string {
    return `${this.projectUrl}/milestones/${milestoneId}/deliverables`;
  }

  async openDeliverables(milestone: Milestone): Promise<void> {
    if (this.deliverablesLoading() || this.saving() || this.showForm()) return;

    this.deliverableMilestoneId.set(milestone.id);
    this.deliverablesLoading.set(true);
    this.deliverablesLoaded.set(false);
    this.error.set('');
    this.notice.set('');
    this.editingDeliverable.set(null);
    try {
      const items = await firstValueFrom(
        this.http.get<Deliverable[]>(this.deliverablesUrl(milestone.id), this.options),
      );

      this.deliverables.set(items);
      this.deliverablesLoaded.set(true);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load deliverables.'));
    } finally {
      this.deliverablesLoading.set(false);
    }
  }

  async saveDeliverable(event: Event, milestone: Milestone, form: HTMLFormElement): Promise<void> {
    event.preventDefault();

    if (
      this.saving() ||
      this.showForm() ||
      this.deliverablesLoading() ||
      !this.deliverablesLoaded() ||
      this.deliverableMilestoneId() !== milestone.id
    ) {
      return;
    }

    this.error.set('');
    this.notice.set('');

    const fields = new FormData(form);
    const name = String(fields.get('name') ?? '').trim();
    const dueDate = String(fields.get('dueDate') ?? '');
    const earliest = this.phaseStartDate(milestone.phaseId);

    if (name.length < 2 || name.length > 150) {
      this.error.set('Enter a deliverable name between 2 and 150 characters.');
      return;
    }

    if (!earliest || !dueDate || dueDate < earliest || dueDate > milestone.dueDate) {
      this.error.set('Choose a due date from the phase start to the milestone deadline.');
      return;
    }

    const editing = this.editingDeliverable();
    const status = editing ? String(fields.get('status') ?? '') : 'Pending';

    if (!this.deliverableStatuses.includes(status)) {
      this.error.set('Select a valid deliverable status.');
      return;
    }

    const url = this.deliverablesUrl(milestone.id);
    const body = { name, dueDate, status };

    this.saving.set(true);

    try {
      const request = editing
        ? this.http.put<Deliverable>(`${url}/${editing.id}`, body, this.options)
        : this.http.post<Deliverable>(url, body, this.options);

      const saved = await firstValueFrom(request);

      this.deliverables.update((items) =>
        editing ? items.map((item) => (item.id === saved.id ? saved : item)) : [...items, saved],
      );

      form.reset();
      this.editingDeliverable.set(null);
      this.notice.set(`${saved.name} was ${editing ? 'updated' : 'created'}.`);
    } catch (error) {
      const message = editing
        ? 'Could not update the deliverable.'
        : 'Could not create the deliverable.';

      this.error.set(this.requestError(error, message));
    } finally {
      this.saving.set(false);
    }
  }
  async deleteDeliverable(milestone: Milestone, item: Deliverable): Promise<void> {
    if (
      this.saving() ||
      this.showForm() ||
      this.editingDeliverable() ||
      this.deliverablesLoading() ||
      !this.deliverablesLoaded() ||
      this.deliverableMilestoneId() !== milestone.id
    ) {
      return;
    }

    if (!window.confirm(`Delete "${item.name}"? This cannot be undone.`)) return;

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(
        this.http.delete<void>(`${this.deliverablesUrl(milestone.id)}/${item.id}`, this.options),
      );

      this.deliverables.update((items) =>
        items.filter((deliverable) => deliverable.id !== item.id),
      );
      this.notice.set(`${item.name} was deleted.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not delete the deliverable.'));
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
