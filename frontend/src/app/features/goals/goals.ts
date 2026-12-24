import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DecimalPipe } from '@angular/common';
interface ProjectGoal {
  id: string;
  title: string;
  targetValue: number;
  currentValue: number;
  dueDate: string;
  status: string;
}
interface GoalTaskOption {
  id: string;
  title: string;
}

interface GoalTaskLink {
  id: string;
  taskId: string;
  weight: number;
}
@Component({
  selector: 'app-goals',
  templateUrl: './goals.html',
  styleUrl: './goals.css',
  imports: [DecimalPipe],
  host: { '[class.readonly]': '!canManage()' },
})
export class Goals implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);

  readonly goals = signal<ProjectGoal[]>([]);
  readonly loading = signal(true);
  readonly loadFailed = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  readonly linkedGoalId = signal<string | null>(null);
  readonly linksLoading = signal(false);
  readonly linksLoaded = signal(false);
  readonly projectTasks = signal<GoalTaskOption[]>([]);
  readonly goalLinks = signal<GoalTaskLink[]>([]);

  readonly linkedGoal = computed(() =>
    this.goals().find((goal) => goal.id === this.linkedGoalId()),
  );

  readonly availableGoalTasks = computed(() => {
    const linkedTaskIds = new Set(this.goalLinks().map((link) => link.taskId));
    return this.projectTasks().filter((task) => !linkedTaskIds.has(task.id));
  });
  private get url(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}/goals`;
  }

  private get options() {
    return {
      headers: { Authorization: `Bearer ${this.accessToken()}` },
    };
  }

  ngOnInit(): void {
    void this.loadGoals();
  }

  async loadGoals(): Promise<void> {
    this.loading.set(true);
    this.loadFailed.set(false);
    this.error.set('');

    try {
      const goals = await firstValueFrom(this.http.get<ProjectGoal[]>(this.url, this.options));
      this.goals.set(goals);
    } catch (error) {
      this.loadFailed.set(true);
      this.error.set(this.requestError(error, 'Could not load goals.'));
    } finally {
      this.loading.set(false);
    }
  }

  async saveGoal(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;

    this.error.set('');
    this.notice.set('');

    const fields = new FormData(form);
    const title = String(fields.get('title') ?? '').trim();
    const target = String(fields.get('targetValue') ?? '');
    const current = String(fields.get('currentValue') ?? '');
    const targetValue = Number(target);
    const currentValue = Number(current);
    const dueDate = String(fields.get('dueDate') ?? '');

    if (title.length < 2 || title.length > 150) {
      this.error.set('Enter a goal title between 2 and 150 characters.');
      return;
    }

    if (!target || !Number.isFinite(targetValue) || targetValue < 0.01 || targetValue > 999999999) {
      this.error.set('Enter a target between 0.01 and 999,999,999.');
      return;
    }

    if (
      !current ||
      !Number.isFinite(currentValue) ||
      currentValue < 0 ||
      currentValue > 999999999
    ) {
      this.error.set('Enter a current value between 0 and 999,999,999.');
      return;
    }

    if (!dueDate) {
      this.error.set('Choose a due date.');
      return;
    }

    const editing = this.editingGoal();
    const fieldsToSave = { title, targetValue, currentValue, dueDate };

    this.saving.set(true);

    try {
      const request = editing
        ? this.http.put<ProjectGoal>(
            `${this.url}/${editing.id}`,
            { ...fieldsToSave, status: editing.status },
            this.options,
          )
        : this.http.post<ProjectGoal>(
            this.url,
            { ...fieldsToSave, parentId: null, status: 'Planned' },
            this.options,
          );

      const saved = await firstValueFrom(request);

      this.goals.update((goals) =>
        editing ? goals.map((goal) => (goal.id === saved.id ? saved : goal)) : [...goals, saved],
      );

      this.closeGoalForm();
      this.notice.set(`${saved.title} was ${editing ? 'updated' : 'created'}.`);
    } catch (error) {
      const message = editing ? 'Could not update the goal.' : 'Could not create the goal.';
      this.error.set(this.requestError(error, message));
    } finally {
      this.saving.set(false);
    }
  }
  readonly editingGoal = signal<ProjectGoal | null>(null);

  openGoalForm(goal: ProjectGoal | null = null): void {
    this.editingGoal.set(goal);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  closeGoalForm(): void {
    this.showForm.set(false);
    this.editingGoal.set(null);
    this.error.set('');
  }
  async openGoalTasks(goal: ProjectGoal): Promise<void> {
    if (this.linksLoading() || this.saving() || this.showForm()) return;

    this.linkedGoalId.set(goal.id);
    this.linksLoading.set(true);
    this.linksLoaded.set(false);
    this.error.set('');
    this.notice.set('');

    const projectUrl = `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;

    try {
      const [tasks, links] = await Promise.all([
        firstValueFrom(this.http.get<GoalTaskOption[]>(`${projectUrl}/tasks`, this.options)),
        firstValueFrom(this.http.get<GoalTaskLink[]>(`${this.url}/${goal.id}/tasks`, this.options)),
      ]);

      this.projectTasks.set(tasks);
      this.goalLinks.set(links);
      this.linksLoaded.set(true);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load linked tasks.'));
    } finally {
      this.linksLoading.set(false);
    }
  }

  goalTaskTitle(taskId: string): string {
    return this.projectTasks().find((task) => task.id === taskId)?.title ?? 'Task unavailable';
  }

  async addGoalTask(event: Event, goal: ProjectGoal, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (
      this.saving() ||
      this.linksLoading() ||
      !this.linksLoaded() ||
      this.showForm() ||
      this.linkedGoalId() !== goal.id
    )
      return;

    this.error.set('');
    this.notice.set('');

    const fields = new FormData(form);
    const taskId = String(fields.get('taskId') ?? '');
    const weight = Number(fields.get('weight') ?? '');

    if (
      !this.availableGoalTasks().some((task) => task.id === taskId) ||
      !Number.isFinite(weight) ||
      weight < 0.01 ||
      weight > 1000000
    ) {
      this.error.set('Choose a task and enter a weight between 0.01 and 1,000,000.');
      return;
    }

    this.saving.set(true);

    try {
      const link = await firstValueFrom(
        this.http.post<GoalTaskLink>(
          `${this.url}/${goal.id}/tasks`,
          { goalId: goal.id, taskId, weight },
          this.options,
        ),
      );

      this.goalLinks.update((links) => [...links, link]);
      this.notice.set('Task linked to the goal.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not link the task.'));
    } finally {
      this.saving.set(false);
    }
  }

  async removeGoalTask(goal: ProjectGoal, link: GoalTaskLink): Promise<void> {
    if (
      this.saving() ||
      this.linksLoading() ||
      !this.linksLoaded() ||
      this.showForm() ||
      this.linkedGoalId() !== goal.id
    )
      return;

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(
        this.http.delete<void>(`${this.url}/${goal.id}/tasks/${link.id}`, this.options),
      );

      this.goalLinks.update((links) => links.filter((item) => item.id !== link.id));
      this.notice.set('Task link removed.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not remove the task link.'));
    } finally {
      this.saving.set(false);
    }
  }
  async updateGoalTaskWeight(
    event: Event,
    goal: ProjectGoal,
    link: GoalTaskLink,
    weight: number,
  ): Promise<void> {
    event.preventDefault();

    if (
      this.saving() ||
      this.showForm() ||
      this.linksLoading() ||
      !this.linksLoaded() ||
      this.linkedGoalId() !== goal.id
    ) {
      return;
    }

    this.error.set('');
    this.notice.set('');

    if (!Number.isFinite(weight) || weight < 0.01 || weight > 1000000) {
      this.error.set('Enter a weight between 0.01 and 1,000,000.');
      return;
    }

    this.saving.set(true);

    try {
      const updated = await firstValueFrom(
        this.http.put<GoalTaskLink>(
          `${this.url}/${goal.id}/tasks/${link.id}`,
          { weight },
          this.options,
        ),
      );

      this.goalLinks.update((links) =>
        links.map((item) => (item.id === updated.id ? updated : item)),
      );
      this.notice.set('Task weight updated.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not update the task weight.'));
    } finally {
      this.saving.set(false);
    }
  }
  async deleteGoal(goal: ProjectGoal): Promise<void> {
    if (this.loading() || this.saving() || this.showForm() || this.linksLoading()) {
      return;
    }

    if (!window.confirm(`Delete "${goal.title}"? This cannot be undone.`)) {
      return;
    }

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(this.http.delete<void>(`${this.url}/${goal.id}`, this.options));

      this.goals.update((goals) => goals.filter((item) => item.id !== goal.id));

      if (this.linkedGoalId() === goal.id) {
        this.linkedGoalId.set(null);
        this.goalLinks.set([]);
        this.linksLoaded.set(false);
      }

      this.notice.set(`${goal.title} was deleted.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not delete the goal.'));
    } finally {
      this.saving.set(false);
    }
  }
  private requestError(error: unknown, fallback: string): string {
    if (!(error instanceof HttpErrorResponse)) return fallback;
    if (error.status === 401) return 'Please sign out and sign in again.';
    if (error.status === 403) return 'Your account lacks permission for this action.';

    if (error.error?.errors) {
      return Object.values(error.error.errors).flat().join(' ');
    }

    if (typeof error.error?.message === 'string') return error.error.message;

    return error.status ? `${fallback} The API returned HTTP ${error.status}.` : fallback;
  }
}