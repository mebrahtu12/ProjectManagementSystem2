import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DatePipe } from '@angular/common';
interface Sprint {
  id: string;
  name: string;
  goal: string;
  startDate: string;
  endDate: string;
  status: string;
}
interface SprintProjectTask {
  id: string;
  title: string;
}

interface SprintTaskAssignment {
  id: string;
  taskId: string;
}
interface SprintReport {
  id: string;
  committedPoints: number;
  completedPoints: number;
  velocity: number;
  generatedAt: string;
}
@Component({
  selector: 'app-sprints',
  templateUrl: './sprints.html',
  styleUrl: './sprints.css',
    imports: [DatePipe],
  host: {
    '[class.readonly]': '!canManage()',
    '[class.member-only]': '!canManageTasks()',
  },
})
export class Sprints implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);
  readonly canManageTasks = input(false);

  readonly sprints = signal<Sprint[]>([]);
  
  readonly loading = signal(true);
  readonly loadFailed = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
readonly selectedSprintId = signal<string | null>(null);
readonly sprintTasksLoading = signal(false);
readonly sprintTasksLoaded = signal(false);
readonly projectTasks = signal<SprintProjectTask[]>([]);
readonly sprintAssignments = signal<SprintTaskAssignment[]>([]);
readonly reportSprintId = signal<string | null>(null);
readonly reports = signal<SprintReport[]>([]);
readonly reportsLoading = signal(false);
readonly reportsLoaded = signal(false);

readonly reportSprint = computed(() =>
  this.sprints().find(sprint => sprint.id === this.reportSprintId()),
);
readonly selectedSprint = computed(() =>
  this.sprints().find(sprint => sprint.id === this.selectedSprintId()),
);

readonly availableSprintTasks = computed(() => {
  const assignedIds = new Set(this.sprintAssignments().map(item => item.taskId));
  return this.projectTasks().filter(task => !assignedIds.has(task.id));
});
  private get url(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}/sprints`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  ngOnInit(): void {
    void this.loadSprints();
  }

  async loadSprints(): Promise<void> {
    this.loading.set(true);
    this.loadFailed.set(false);
    this.error.set('');

    try {
      const sprints = await firstValueFrom(
        this.http.get<Sprint[]>(this.url, this.options),
      );
      this.sprints.set(sprints);
    } catch (error) {
      this.loadFailed.set(true);
      this.error.set(this.requestError(error, 'Could not load sprints.'));
    } finally {
      this.loading.set(false);
    }
  }
readonly editingSprint = signal<Sprint | null>(null);

openSprintForm(sprint: Sprint | null = null): void {
  this.editingSprint.set(sprint);
  this.error.set('');
  this.notice.set('');
  this.showForm.set(true);
}

closeSprintForm(): void {
  this.showForm.set(false);
  this.editingSprint.set(null);
  this.error.set('');
}
  async saveSprint(event: Event, form: HTMLFormElement): Promise<void> {
  event.preventDefault();
  if (this.saving()) return;

  this.error.set('');
  this.notice.set('');

  const editing = this.editingSprint();
  const fields = new FormData(form);
  const name = String(fields.get('name') ?? '').trim();
  const goal = String(fields.get('goal') ?? '').trim();
  const startDate = String(fields.get('startDate') ?? '');
  const endDate = String(fields.get('endDate') ?? '');

  if (name.length < 2 || name.length > 100) {
    this.error.set('Enter a sprint name between 2 and 100 characters.');
    return;
  }

  if (goal.length > 1000) {
    this.error.set('Keep the sprint goal to 1000 characters or fewer.');
    return;
  }

  if (!startDate || !endDate || endDate < startDate) {
    this.error.set('Choose an end date on or after the start date.');
    return;
  }

  const body = { name, goal, startDate, endDate };
  this.saving.set(true);

  try {
    const request = editing
      ? this.http.put<Sprint>(`${this.url}/${editing.id}`, body, this.options)
      : this.http.post<Sprint>(this.url, body, this.options);

    const saved = await firstValueFrom(request);

    this.sprints.update(items =>
      editing
        ? items.map(item => item.id === saved.id ? saved : item)
        : [...items, saved],
    );

    this.closeSprintForm();
    this.notice.set(`${saved.name} was ${editing ? 'updated' : 'created'}.`);
  } catch (error) {
    const message = editing ? 'Could not update the sprint.' : 'Could not create the sprint.';
    this.error.set(this.requestError(error, message));
  } finally {
    this.saving.set(false);
  }
}
async changeSprintStatus(
  sprint: Sprint,
  status: 'Active' | 'Completed',
): Promise<void> {
  if (this.saving() || this.showForm()) return;

  this.error.set('');
  this.notice.set('');
  this.saving.set(true);

  try {
   const updated = await firstValueFrom(
  this.http.patch<Sprint>(
    `${this.url}/${sprint.id}/status`,
    { status },
    this.options,
  ),
);

    this.sprints.update(items =>
      items.map(item => item.id === updated.id ? updated : item),
    );

    this.notice.set(
      status === 'Active'
        ? `${updated.name} was started.`
        : `${updated.name} was completed.`,
    );
  } catch (error) {
    this.error.set(this.requestError(error, 'Could not update the sprint status.'));
  } finally {
    this.saving.set(false);
  }
}
async openSprintTasks(sprint: Sprint): Promise<void> {
  if (this.sprintTasksLoading() || this.saving() || this.showForm()) return;

  this.selectedSprintId.set(sprint.id);
  this.sprintTasksLoading.set(true);
  this.sprintTasksLoaded.set(false);
  this.error.set('');
  this.notice.set('');

  const projectUrl =
    `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;

  try {
    const [tasks, assignments] = await Promise.all([
      firstValueFrom(
        this.http.get<SprintProjectTask[]>(`${projectUrl}/tasks`, this.options),
      ),
      firstValueFrom(
        this.http.get<SprintTaskAssignment[]>(
          `${this.url}/${sprint.id}/tasks`,
          this.options,
        ),
      ),
    ]);

    this.projectTasks.set(tasks);
    this.sprintAssignments.set(assignments);
    this.sprintTasksLoaded.set(true);
  } catch (error) {
    this.error.set(this.requestError(error, 'Could not load sprint tasks.'));
  } finally {
    this.sprintTasksLoading.set(false);
  }
}

sprintTaskTitle(taskId: string): string {
  return this.projectTasks().find(task => task.id === taskId)?.title
    ?? 'Task unavailable';
}

async changeSprintAssignment(
  sprint: Sprint,
  taskId: string,
  action: 'add' | 'remove',
): Promise<void> {
  if (!taskId || this.saving() || this.showForm() || this.sprintTasksLoading() ||
      !this.sprintTasksLoaded() || this.selectedSprintId() !== sprint.id ||
      sprint.status === 'Completed' || sprint.status === 'Cancelled') {
    return;
  }

  this.error.set('');
  this.notice.set('');
  this.saving.set(true);

  const assignmentUrl = `${this.url}/${sprint.id}/tasks/${taskId}`;

  try {
    if (action === 'add') {
      const assignment = await firstValueFrom(
        this.http.post<SprintTaskAssignment>(assignmentUrl, null, this.options),
      );
      this.sprintAssignments.update(items => [...items, assignment]);
      this.notice.set('Task added to the sprint.');
    } else {
      await firstValueFrom(this.http.delete<void>(assignmentUrl, this.options));
      this.sprintAssignments.update(items => items.filter(item => item.taskId !== taskId));
      this.notice.set('Task removed from the sprint.');
    }
  } catch (error) {
    const message = action === 'add'
      ? 'Could not add the task to the sprint.'
      : 'Could not remove the task from the sprint.';
    this.error.set(this.requestError(error, message));
  } finally {
    this.saving.set(false);
  }
}
async openSprintReports(sprint: Sprint): Promise<void> {
  if (this.reportsLoading() || this.saving() || this.showForm()) return;

  this.reportSprintId.set(sprint.id);
  this.reportsLoading.set(true);
  this.reportsLoaded.set(false);
  this.error.set('');
  this.notice.set('');

  try {
    const reports = await firstValueFrom(
      this.http.get<SprintReport[]>(
        `${this.url}/${sprint.id}/reports`,
        this.options,
      ),
    );

    this.reports.set(reports.sort((a, b) =>
      Date.parse(b.generatedAt) - Date.parse(a.generatedAt),
    ));
    this.reportsLoaded.set(true);
  } catch (error) {
    this.error.set(this.requestError(error, 'Could not load sprint reports.'));
  } finally {
    this.reportsLoading.set(false);
  }
}

async generateSprintReport(sprint: Sprint): Promise<void> {
  if (this.saving() || this.showForm() || this.reportsLoading() ||
      !this.reportsLoaded() || this.reportSprintId() !== sprint.id) {
    return;
  }

  this.error.set('');
  this.notice.set('');
  this.saving.set(true);

  try {
    const report = await firstValueFrom(
      this.http.post<SprintReport>(
        `${this.url}/${sprint.id}/reports/generate`,
        null,
        this.options,
      ),
    );

    this.reports.update(reports => [report, ...reports]);
    this.notice.set('Sprint report generated.');
  } catch (error) {
    this.error.set(this.requestError(error, 'Could not generate the sprint report.'));
  } finally {
    this.saving.set(false);
  }
}
async deleteSprint(sprint: Sprint): Promise<void> {
  if (this.saving() || this.showForm() ||
      this.sprintTasksLoading() || this.reportsLoading()) {
    return;
  }

  if (!window.confirm(`Delete "${sprint.name}"? This cannot be undone.`)) return;

  this.error.set('');
  this.notice.set('');
  this.saving.set(true);

  try {
    await firstValueFrom(
      this.http.delete<void>(`${this.url}/${sprint.id}`, this.options),
    );

    this.sprints.update(items => items.filter(item => item.id !== sprint.id));

    if (this.selectedSprintId() === sprint.id) {
      this.selectedSprintId.set(null);
    }

    if (this.reportSprintId() === sprint.id) {
      this.reportSprintId.set(null);
    }

    this.notice.set(`${sprint.name} was deleted.`);
  } catch (error) {
    this.error.set(this.requestError(error, 'Could not delete the sprint.'));
  } finally {
    this.saving.set(false);
  }
}
  private requestError(error: unknown, fallback: string): string {
    if (!(error instanceof HttpErrorResponse)) return fallback;
    if (error.status === 401) return 'Please sign out and sign in again.';
    if (error.status === 403) return 'Your account lacks permission for this action.';

    const validationErrors = error.error?.errors;
    if (validationErrors) return Object.values(validationErrors).flat().join(' ');
    if (typeof error.error?.message === 'string') return error.error.message;

    return error.status ? `${fallback} The API returned HTTP ${error.status}.` : fallback;
  }
}