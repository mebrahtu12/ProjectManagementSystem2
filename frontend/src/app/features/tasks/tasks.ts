import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { TaskAssignees } from '../task-assignees/task-assignees';
interface NamedItem {
  id: string;
  name: string;
}

interface Phase extends NamedItem {
  startDate: string;
  endDate: string;
}

interface Milestone extends NamedItem {
  phaseId: string;
  dueDate: string;
}

interface TaskStatus extends NamedItem {
  category: string;
}

interface TaskFields {
  title: string;
  description: string;
  phaseId: string;
  milestoneId: string;
  statusId: string;
  priorityId: string;
  startDate: string;
  dueDate: string;
  estimate: number;
  sortKey: string;
}

interface ProjectTask extends TaskFields {
  id: string;
}

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.html',
  styleUrl: './tasks.css',
  imports: [TaskAssignees],
})
export class Tasks implements OnInit {
  private readonly http = inject(HttpClient);
  readonly editingTask = signal<ProjectTask | null>(null);
  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly projectStartDate = input.required<string>();
  readonly projectDueDate = input.required<string>();
  readonly accessToken = input.required<string>();

  readonly tasks = signal<ProjectTask[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly loaded = signal(false);
  readonly showForm = signal(false);
  readonly showPriorityForm = signal(false);
  readonly showStatusForm = signal(false);
  readonly searchText = signal('');
  readonly statusFilter = signal('');
  readonly assigneeTaskId = signal<string | null>(null);
  readonly overdueOnly = signal(false);
  readonly sortOrder = signal<'default' | 'dueDate' | 'title'>('default');

  setSortOrder(value: string): void {
    if (value === 'default' || value === 'dueDate' || value === 'title') {
      this.sortOrder.set(value);
    }
  }
  readonly error = signal('');
  readonly notice = signal('');

  private readonly phases = signal<Phase[]>([]);
  private readonly milestones = signal<Milestone[]>([]);
  readonly editingDueDateLimit = computed(() => {
    const task = this.editingTask();
    if (!task) return '';

    const phase = this.phases().find((item) => item.id === task.phaseId);
    const milestone = this.milestones().find((item) => item.id === task.milestoneId);

    if (!phase || !milestone) return '';

    return phase.endDate < milestone.dueDate ? phase.endDate : milestone.dueDate;
  });
  private readonly statuses = signal<TaskStatus[]>([]);
  readonly filterStatuses = this.statuses.asReadonly();
  readonly draggedTaskId = signal<string | null>(null);

  readonly canDragTasks = computed(
    () => !this.busy() && !this.showForm() && !this.showPriorityForm() && !this.showStatusForm(),
  );

  startTaskDrag(event: DragEvent, task: ProjectTask): void {
    if (!this.canDragTasks() || !event.dataTransfer) {
      event.preventDefault();
      return;
    }

    event.dataTransfer.setData('text/plain', task.id);
    event.dataTransfer.effectAllowed = 'move';
    this.draggedTaskId.set(task.id);
  }
  milestoneName(milestoneId: string): string {
    return (
      this.milestones().find((milestone) => milestone.id === milestoneId)?.name ??
      'Milestone unavailable'
    );
  }
  allowTaskDrop(event: DragEvent, statusId: string): void {
    if (
      !this.draggedTaskId() ||
      !this.canDragTasks() ||
      !this.filterStatuses().some((status) => status.id === statusId)
    ) {
      return;
    }

    event.preventDefault();

    if (event.dataTransfer) {
      event.dataTransfer.dropEffect = 'move';
    }
  }

  dropTask(event: DragEvent, statusId: string): void {
    const taskId = this.draggedTaskId();
    if (!taskId || !this.canDragTasks()) return;

    event.preventDefault();
    this.draggedTaskId.set(null);

    const task = this.tasks().find((item) => item.id === taskId);

    if (task) {
      void this.updateTaskStatus(task, statusId);
    }
  }
  readonly visibleTasks = computed(() => {
    const search = this.searchText().trim().toLowerCase();
    const statusId = this.statusFilter();
    const overdueOnly = this.overdueOnly();
    const matchingTasks = this.tasks().filter((task) => {
      const matchesStatus = !statusId || task.statusId === statusId;
      const matchesSearch =
        task.title.toLowerCase().includes(search) ||
        (task.description ?? '').toLowerCase().includes(search);

      return matchesStatus && matchesSearch && (!overdueOnly || this.isOverdue(task));
    });
    const sort = this.sortOrder();

    if (sort === 'dueDate') {
      matchingTasks.sort(
        (a, b) => a.dueDate.localeCompare(b.dueDate) || a.title.localeCompare(b.title),
      );
    } else if (sort === 'title') {
      matchingTasks.sort((a, b) =>
        a.title.localeCompare(b.title, undefined, { sensitivity: 'base' }),
      );
    }

    return matchingTasks;
  });
  readonly viewMode = signal<'list' | 'board'>('list');

  readonly taskGroups = computed(() => {
    const tasks = this.visibleTasks();

    if (this.viewMode() === 'list') {
      return [{ id: 'all', name: 'All tasks', tasks }];
    }

    const statuses = this.filterStatuses();
    const selectedStatusId = this.statusFilter();

    const groups = statuses
      .filter((status) => !selectedStatusId || status.id === selectedStatusId)
      .map((status) => ({
        id: status.id,
        name: status.name,
        tasks: tasks.filter((task) => task.statusId === status.id),
      }));

    const knownStatusIds = new Set(statuses.map((status) => status.id));
    const ungrouped = tasks.filter((task) => !knownStatusIds.has(task.statusId));

    if (ungrouped.length) {
      groups.push({ id: 'unknown', name: 'Unknown status', tasks: ungrouped });
    }

    return groups;
  });
  readonly taskProgress = computed(() => {
    const tasks = this.tasks();
    const categories = new Map(this.filterStatuses().map((status) => [status.id, status.category]));

    let completed = 0;
    let cancelled = 0;

    for (const task of tasks) {
      const category = categories.get(task.statusId);

      if (category === 'Done') completed++;
      if (category === 'Cancelled') cancelled++;
    }

    const activeTotal = tasks.length - cancelled;

    return {
      total: tasks.length,
      open: activeTotal - completed,
      completed,
      cancelled,
      percent: activeTotal ? Math.round((completed / activeTotal) * 100) : 0,
    };
  });

  isOverdue(task: ProjectTask): boolean {
    const category = this.filterStatuses().find((status) => status.id === task.statusId)?.category;

    if (!task.dueDate || category === 'Done' || category === 'Cancelled') {
      return false;
    }

    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    const today = `${now.getFullYear()}-${month}-${day}`;

    return task.dueDate < today;
  }
  createPriority(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();

    return this.run('Could not create the priority.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const color = String(fields.get('color') ?? '');

      if (name.length < 2 || name.length > 50) {
        this.error.set('Enter a priority name between 2 and 50 characters.');
        return;
      }

      if (
        this.priorities().some((priority) => priority.name.toLowerCase() === name.toLowerCase())
      ) {
        this.error.set('A priority with that name already exists in this project.');
        return;
      }

      const created = await this.post<NamedItem>('/task-priorities', {
        name,
        color,
      });

      this.priorities.update((priorities) => [...priorities, created]);
      this.showPriorityForm.set(false);
      this.notice.set(`${created.name} priority was created.`);
    });
  }
  createStatus(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();

    return this.run('Could not create the status.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const category = String(fields.get('category') ?? '');
      const sortOrder = Number(fields.get('sortOrder'));

      if (name.length < 2 || name.length > 50) {
        this.error.set('Enter a status name between 2 and 50 characters.');
        return;
      }

      if (this.statuses().some((status) => status.name.toLowerCase() === name.toLowerCase())) {
        this.error.set('A status with that name already exists in this project.');
        return;
      }

      const created = await this.post<TaskStatus>('/task-statuses', {
        name,
        category,
        sortOrder,
      });

      this.statuses.update((statuses) => [...statuses, created]);
      this.showStatusForm.set(false);
      this.notice.set(`${created.name} status was created.`);
    });
  }
  clearFilters(): void {
    this.searchText.set('');
    this.statusFilter.set('');
    this.overdueOnly.set(false);
  }
  private readonly priorities = signal<NamedItem[]>([]);
  readonly priorityOptions = this.priorities.asReadonly();

  priorityName(priorityId: string): string {
    return (
      this.priorities().find((priority) => priority.id === priorityId)?.name ?? 'Unknown priority'
    );
  }

  readonly doneStatus = computed(() =>
    this.statuses().find((status) => status.category === 'Done'),
  );

  private readonly todoStatus = computed(() =>
    this.statuses().find((status) => status.category === 'ToDo'),
  );

  private readonly firstMilestone = computed(() =>
    this.milestones().find((milestone) =>
      this.phases().some((phase) => phase.id === milestone.phaseId),
    ),
  );
  readonly newTaskMilestoneId = signal('');

  readonly availableMilestones = computed(() => {
    const phaseIds = new Set(this.phases().map((phase) => phase.id));

    return this.milestones().filter((milestone) => phaseIds.has(milestone.phaseId));
  });

  readonly newTaskMilestone = computed<Milestone | null>(() => {
    const options = this.availableMilestones();

    return (
      options.find((milestone) => milestone.id === this.newTaskMilestoneId()) ?? options[0] ?? null
    );
  });

  readonly newTaskDates = computed(() => {
    const milestone = this.newTaskMilestone();
    const phase = this.phases().find((item) => item.id === milestone?.phaseId);

    if (!milestone || !phase) return null;

    return {
      startDate: phase.startDate,
      dueDate: phase.endDate < milestone.dueDate ? phase.endDate : milestone.dueDate,
    };
  });
  readonly setupNeeded = computed(
    () =>
      !this.firstMilestone() ||
      !this.todoStatus() ||
      !this.doneStatus() ||
      !this.priorities().length,
  );

  private get baseUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  private get<T>(path: string): Promise<T> {
    return firstValueFrom(this.http.get<T>(this.baseUrl + path, this.options));
  }

  private post<T>(path: string, body: object): Promise<T> {
    return firstValueFrom(this.http.post<T>(this.baseUrl + path, body, this.options));
  }

  ngOnInit(): void {
    void this.load();
  }

  async load(): Promise<void> {
    this.loading.set(true);
    this.error.set('');

    try {
      await this.fetchData();
    } catch (error) {
      this.loaded.set(false);
      this.error.set(this.requestError(error, 'Could not load tasks.'));
    } finally {
      this.loading.set(false);
    }
  }

  private async fetchData(): Promise<void> {
    const [tasks, phases, milestones, statuses, priorities] = await Promise.all([
      this.get<ProjectTask[]>('/tasks'),
      this.get<Phase[]>('/phases'),
      this.get<Milestone[]>('/milestones'),
      this.get<TaskStatus[]>('/task-statuses'),
      this.get<NamedItem[]>('/task-priorities'),
    ]);

    this.tasks.set(tasks);
    this.phases.set(phases);
    this.milestones.set(milestones);
    this.statuses.set(statuses);
    this.priorities.set(priorities);
    this.loaded.set(true);
  }

  setup(): Promise<void> {
    return this.run('Could not set up tasks.', async () => {
      // Reload before creating defaults so a retry can reuse anything already saved.
      await this.fetchData();

      if (!this.firstMilestone()) {
        const phase =
          this.phases()[0] ??
          (await this.post<Phase>('/phases', {
            name: 'Delivery',
            sortOrder: 1,
            startDate: this.projectStartDate(),
            endDate: this.projectDueDate(),
          }));

        await this.post('/milestones', {
          name: 'Project delivery',
          phaseId: phase.id,
          dueDate: phase.endDate,
          status: 'Planned',
        });
      }

      if (!this.todoStatus()) {
        await this.post('/task-statuses', {
          name: 'To do',
          category: 'ToDo',
          sortOrder: 1,
        });
      }

      if (!this.doneStatus()) {
        await this.post('/task-statuses', {
          name: 'Done',
          category: 'Done',
          sortOrder: 2,
        });
      }

      if (!this.priorities().length) {
        await this.post('/task-priorities', { name: 'Normal', color: '#64748b' });
      }

      await this.fetchData();
      this.notice.set('Task setup is ready.');
    });
  }
  startCreate(): void {
    this.editingTask.set(null);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
    this.newTaskMilestoneId.set('');
  }

  startEdit(task: ProjectTask): void {
    this.editingTask.set(task);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  cancelForm(): void {
    this.showForm.set(false);
    this.editingTask.set(null);
    this.error.set('');
  }
  saveTask(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();

    const editing = this.editingTask();
    const fallback = editing ? 'Could not update the task.' : 'Could not create the task.';

    return this.run(fallback, async () => {
      const fields = new FormData(form);
      const title = String(fields.get('title') ?? '').trim();
      const description = String(fields.get('description') ?? '').trim();

      if (title.length < 2) {
        this.error.set('Enter a task title with at least two characters.');
        return;
      }
      const priorityId = String(fields.get('priorityId') ?? '');

      if (!this.priorities().some((priority) => priority.id === priorityId)) {
        this.error.set('Select a valid task priority.');
        return;
      }
      if (editing) {
        const statusId = String(fields.get('statusId') ?? '');

        if (!this.filterStatuses().some((status) => status.id === statusId)) {
          this.error.set('Select a valid task status.');
          return;
        }
        const dueDate = String(fields.get('dueDate') ?? '');
        const latestDueDate = this.editingDueDateLimit();

        if (!dueDate || dueDate < editing.startDate || (latestDueDate && dueDate > latestDueDate)) {
          this.error.set(
            'Choose a due date between the task start date and the latest allowed date.',
          );
          return;
        }
        const payload: TaskFields = {
          title,
          description,
          phaseId: editing.phaseId,
          milestoneId: editing.milestoneId,
          statusId,
          priorityId,
          startDate: editing.startDate,
          dueDate,
          estimate: editing.estimate,
          sortKey: editing.sortKey,
        };

        const updated = await firstValueFrom(
          this.http.put<ProjectTask>(`${this.baseUrl}/tasks/${editing.id}`, payload, this.options),
        );

        this.tasks.update((tasks) =>
          tasks.map((task) => (task.id === updated.id ? updated : task)),
        );
        this.notice.set('Task updated.');
      } else {
        const milestone = this.newTaskMilestone();
        const phase = this.phases().find((item) => item.id === milestone?.phaseId);
        const status = this.todoStatus();

        if (!phase || !milestone || !status) {
          this.error.set('Complete task setup first.');
          return;
        }
        const dueDate = String(fields.get('dueDate') ?? '');
        const allowedDates = this.newTaskDates();

        if (
          !allowedDates ||
          !dueDate ||
          dueDate < allowedDates.startDate ||
          dueDate > allowedDates.dueDate
        ) {
          this.error.set('Choose a due date within the allowed range.');
          return;
        }
        const created = await this.post<ProjectTask>('/tasks', {
          title,
          description,
          phaseId: phase.id,
          milestoneId: milestone.id,
          statusId: status.id,
          priorityId,
          parentTaskId: null,
          startDate: phase.startDate,
          dueDate,
          estimate: 0,
          sortKey: '',
        });

        this.tasks.update((tasks) => [...tasks, created]);
        this.notice.set('Task created.');
      }

      this.showForm.set(false);
      this.editingTask.set(null);
    });
  }
  markDone(task: ProjectTask): Promise<void> {
    const done = this.doneStatus();
    return done ? this.updateTaskStatus(task, done.id) : Promise.resolve();
  }

  moveTask(task: ProjectTask, select: HTMLSelectElement): void {
    const statusId = select.value;

    // Show the saved status until the API confirms the move.
    select.value = task.statusId;

    void this.updateTaskStatus(task, statusId);
  }

  private updateTaskStatus(task: ProjectTask, statusId: string): Promise<void> {
    if (statusId === task.statusId || this.showForm()) {
      return Promise.resolve();
    }

    return this.run('Could not update the task status.', async () => {
      const status = this.filterStatuses().find((item) => item.id === statusId);

      if (!status) {
        this.error.set('Select a valid task status.');
        return;
      }

      const { id, ...fields } = task;
      const updated = await firstValueFrom(
        this.http.put<ProjectTask>(
          `${this.baseUrl}/tasks/${id}`,
          { ...fields, statusId },
          this.options,
        ),
      );

      this.tasks.update((tasks) => tasks.map((item) => (item.id === id ? updated : item)));

      this.notice.set(`Task moved to ${status.name}.`);
    });
  }
  deleteTask(task: ProjectTask): Promise<void> {
    if (this.busy() || this.showForm()) return Promise.resolve();

    const confirmed = window.confirm(`Delete "${task.title}"?`);
    if (!confirmed) return Promise.resolve();

    return this.run('Could not delete the task.', async () => {
      await firstValueFrom(
        this.http.delete<void>(`${this.baseUrl}/tasks/${task.id}`, this.options),
      );

      this.tasks.update((tasks) => tasks.filter((item) => item.id !== task.id));
      this.notice.set('Task deleted.');
    });
  }
  statusName(statusId: string): string {
    return this.statuses().find((status) => status.id === statusId)?.name ?? 'Unknown';
  }

  private async run(fallback: string, action: () => Promise<void>): Promise<void> {
    if (this.busy()) return;

    this.busy.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await action();
    } catch (error) {
      this.error.set(this.requestError(error, fallback));
    } finally {
      this.busy.set(false);
    }
  }

  private requestError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 401) return 'Please sign out and sign in again.';
      if (error.status === 403) return 'Your account lacks permission for this action.';
      if (typeof error.error?.message === 'string') return error.error.message;
      if (error.status) return `${fallback} The API returned HTTP ${error.status}.`;
    }

    return fallback;
  }
}
