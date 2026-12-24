
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { TaskAssignees } from '../task-assignees/task-assignees';
import { TaskWatchers } from '../task-watchers/task-watchers';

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
  sortOrder: number;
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
  approvalStage?: string;
  approvalComment?: string;
}

interface LabelItem extends NamedItem {
  color: string;
}

interface TaskLabel {
  id: string;
  labelId: string;
  labelName?: string;
  name?: string;
  color: string;
}

interface TaskDependency {
  id: string;
  predecessorTaskId: string;
  successorTaskId: string;
  type: string;
  lagMinutes: number;
}

interface CustomFieldDefinition extends NamedItem {
  fieldType: string;
  options: string;
  isRequired: boolean;
}

interface CustomFieldValue {
  id: string;
  taskId: string;
  fieldDefinitionId: string;
  value: string;
}

interface WorkflowTransition {
  id: string;
  fromStatusId: string;
  toStatusId: string;
  conditions: string;
}

interface Board {
  id: string;
  projectId: string;
  name: string;
  boardType: string;
}

interface BoardColumn {
  id: string;
  boardId: string;
  statusId: string;
  name: string;
  sortOrder: number;
  wipLimit: number;
  taskCount: number;
}

interface BoardTask {
  id: string;
  boardId: string;
  columnId: string;
  taskId: string;
  rank: string;
}

interface SavedView {
  id: string;
  projectId: string;
  ownerId: string;
  name: string;
  viewType: string;
  filterJson: string;
  isShared: boolean;
}

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.html',
  styleUrl: './tasks.css',
  imports: [TaskAssignees, TaskWatchers],
  host: {
    '[class.member-only]': '!canManageTasks()',
    '[class.no-planning]': '!canManagePlanning()',
  },
})
export class Tasks implements OnInit {
  private readonly http = inject(HttpClient);

  readonly editingTask = signal<ProjectTask | null>(null);

  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly projectStartDate = input.required<string>();
  readonly projectDueDate = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManageTasks = input(false);
  readonly canManagePlanning = input(false);

  readonly tasks = signal<ProjectTask[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly loaded = signal(false);

  readonly showForm = signal(false);
  readonly showPriorityForm = signal(false);
  readonly showStatusForm = signal(false);
  readonly editingStatus = signal<TaskStatus | null>(null);
  readonly showCollaborationForm = signal(false);
  readonly collaborationTaskId = signal<string | null>(null);
  readonly collaborationTab = signal<'labels' | 'dependencies' | 'custom-fields'>('labels');
  readonly showWorkflowForm = signal(false);
  readonly showBoardForm = signal(false);
  readonly showSavedViewForm = signal(false);

  readonly searchText = signal('');
  readonly statusFilter = signal('');
  readonly assigneeTaskId = signal<string | null>(null);
  readonly watcherTaskId = signal<string | null>(null);
  readonly overdueOnly = signal(false);
  readonly sortOrder = signal<'default' | 'dueDate' | 'title'>('default');

  readonly error = signal('');
  readonly notice = signal('');

  private readonly phases = signal<Phase[]>([]);
  private readonly milestones = signal<Milestone[]>([]);
  private readonly statuses = signal<TaskStatus[]>([]);
  private readonly priorities = signal<NamedItem[]>([]);
  readonly labels = signal<LabelItem[]>([]);
  readonly taskLabels = signal<TaskLabel[]>([]);
  readonly dependencies = signal<TaskDependency[]>([]);
  readonly customFields = signal<CustomFieldDefinition[]>([]);
  readonly customFieldValues = signal<CustomFieldValue[]>([]);
  readonly transitions = signal<WorkflowTransition[]>([]);
  readonly boards = signal<Board[]>([]);
  readonly boardColumns = signal<BoardColumn[]>([]);
  readonly boardTasks = signal<BoardTask[]>([]);
  readonly savedViews = signal<SavedView[]>([]);
  readonly selectedBoardId = signal('');

  readonly filterStatuses = this.statuses.asReadonly();
  readonly nextStatusSortOrder = computed(() =>
    this.statuses().length
      ? Math.max(...this.statuses().map((status) => status.sortOrder)) + 1
      : 1,
  );
  readonly priorityOptions = this.priorities.asReadonly();

  // ---------------------------------------------------------
  // MILESTONE SELECTION
  // ---------------------------------------------------------

  private readonly firstMilestone = computed(() =>
    this.milestones().find((milestone) =>
      this.phases().some((phase) => phase.id === milestone.phaseId),
    ),
  );

  readonly availableMilestones = computed(() => {
    const phaseIds = new Set(this.phases().map((phase) => phase.id));
    const seen = new Set<string>();

    return this.milestones().filter((milestone) => {
      if (!phaseIds.has(milestone.phaseId) || seen.has(milestone.id)) {
        return false;
      }
      seen.add(milestone.id);
      return true;
    });
  });

  // Selected milestone when creating a task.
  readonly newTaskMilestoneId = signal('');

  readonly newTaskMilestone = computed<Milestone | null>(() => {
    const selectedId = this.newTaskMilestoneId();

    if (!selectedId) {
      return null;
    }

    return (
      this.availableMilestones().find(
        (milestone) => milestone.id === selectedId,
      ) ?? null
    );
  });

  readonly newTaskDates = computed(() => {
    const milestone = this.newTaskMilestone();

    if (!milestone) {
      return null;
    }

    const phase = this.phases().find(
      (item) => item.id === milestone.phaseId,
    );

    if (!phase) {
      return null;
    }

    return {
      startDate: phase.startDate,
      dueDate:
        phase.endDate < milestone.dueDate
          ? phase.endDate
          : milestone.dueDate,
    };
  });

  // Selected milestone when editing an existing task.
  readonly editingMilestoneId = signal('');

  readonly editingMilestone = computed<Milestone | null>(() => {
    const selectedId = this.editingMilestoneId();

    if (!selectedId) {
      return null;
    }

    return (
      this.availableMilestones().find(
        (milestone) => milestone.id === selectedId,
      ) ?? null
    );
  });

  readonly editingMilestonePhase = computed<Phase | null>(() => {
    const milestone = this.editingMilestone();

    if (!milestone) {
      return null;
    }

    return (
      this.phases().find(
        (phase) => phase.id === milestone.phaseId,
      ) ?? null
    );
  });

  readonly editingTaskDates = computed(() => {
    const milestone = this.editingMilestone();
    const phase = this.editingMilestonePhase();

    if (!milestone || !phase) {
      return null;
    }

    return {
      startDate: phase.startDate,
      dueDate:
        phase.endDate < milestone.dueDate
          ? phase.endDate
          : milestone.dueDate,
    };
  });

  selectNewTaskMilestone(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.newTaskMilestoneId.set(select.value);
  }

  selectEditingTaskMilestone(event: Event): void {
    const select = event.target as HTMLSelectElement;
    this.editingMilestoneId.set(select.value);
  }

  // ---------------------------------------------------------
  // EDITING DATE LIMITS
  // ---------------------------------------------------------

  readonly editingDueDateLimit = computed(
    () => this.editingTaskDates()?.dueDate ?? '',
  );

  readonly editingStartDate = computed(
    () => this.editingTaskDates()?.startDate ?? '',
  );

  // Alias used by the task editor HTML.
  readonly editingTaskStartDate = computed(
    () => this.editingStartDate(),
  );

  // ---------------------------------------------------------
  // TASK SETUP
  // ---------------------------------------------------------

  readonly setupNeeded = computed(
    () =>
      !this.todoStatus() ||
      !this.doneStatus() ||
      !this.priorities().length,
  );

  readonly doneStatus = computed(() =>
    this.statuses().find((status) => status.category === 'Done'),
  );

  private readonly todoStatus = computed(() =>
    this.statuses().find((status) => status.category === 'ToDo'),
  );

  // ---------------------------------------------------------
  // FILTERING AND SORTING
  // ---------------------------------------------------------

  setSortOrder(value: string): void {
    if (
      value === 'default' ||
      value === 'dueDate' ||
      value === 'title'
    ) {
      this.sortOrder.set(value);
    }
  }

  clearFilters(): void {
    this.searchText.set('');
    this.statusFilter.set('');
    this.overdueOnly.set(false);
  }

  readonly visibleTasks = computed(() => {
    const search = this.searchText().trim().toLowerCase();
    const statusId = this.statusFilter();
    const overdueOnly = this.overdueOnly();

    const matchingTasks = this.tasks().filter((task) => {
      const matchesStatus =
        !statusId || task.statusId === statusId;

      const matchesSearch =
        task.title.toLowerCase().includes(search) ||
        (task.description ?? '').toLowerCase().includes(search);

      return (
        matchesStatus &&
        matchesSearch &&
        (!overdueOnly || this.isOverdue(task))
      );
    });

    const sort = this.sortOrder();

    if (sort === 'dueDate') {
      matchingTasks.sort(
        (a, b) =>
          a.dueDate.localeCompare(b.dueDate) ||
          a.title.localeCompare(b.title),
      );
    } else if (sort === 'title') {
      matchingTasks.sort((a, b) =>
        a.title.localeCompare(b.title, undefined, {
          sensitivity: 'base',
        }),
      );
    }

    return matchingTasks;
  });

  // ---------------------------------------------------------
  // LIST AND BOARD VIEW
  // ---------------------------------------------------------

  readonly viewMode = signal<'list' | 'board'>('list');

  readonly taskGroups = computed(() => {
    const tasks = this.visibleTasks();

    if (this.viewMode() === 'list') {
      return [{ id: 'all', name: 'All tasks', tasks }];
    }

    const statuses = this.filterStatuses();
    const selectedStatusId = this.statusFilter();

    const groups = statuses
      .filter(
        (status) =>
          !selectedStatusId || status.id === selectedStatusId,
      )
      .map((status) => ({
        id: status.id,
        name: status.name,
        tasks: tasks.filter(
          (task) => task.statusId === status.id,
        ),
      }));

    const knownStatusIds = new Set(
      statuses.map((status) => status.id),
    );

    const ungrouped = tasks.filter(
      (task) => !knownStatusIds.has(task.statusId),
    );

    if (ungrouped.length) {
      groups.push({
        id: 'unknown',
        name: 'Unknown status',
        tasks: ungrouped,
      });
    }

    return groups;
  });

  // ---------------------------------------------------------
  // TASK PROGRESS
  // ---------------------------------------------------------

  readonly taskProgress = computed(() => {
    const tasks = this.tasks();

    const categories = new Map(
      this.filterStatuses().map((status) => [
        status.id,
        status.category,
      ]),
    );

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
      percent: activeTotal
        ? Math.round((completed / activeTotal) * 100)
        : 0,
    };
  });

  isOverdue(task: ProjectTask): boolean {
    const category = this.filterStatuses().find(
      (status) => status.id === task.statusId,
    )?.category;

    if (
      !task.dueDate ||
      category === 'Done' ||
      category === 'Cancelled'
    ) {
      return false;
    }

    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    const today = `${now.getFullYear()}-${month}-${day}`;

    return task.dueDate < today;
  }

  // ---------------------------------------------------------
  // PRIORITIES
  // ---------------------------------------------------------

  priorityName(priorityId: string): string {
    return (
      this.priorities().find(
        (priority) => priority.id === priorityId,
      )?.name ?? 'Unknown priority'
    );
  }

  createPriority(
    event: Event,
    form: HTMLFormElement,
  ): Promise<void> {
    event.preventDefault();

    return this.run(
      'Could not create the priority.',
      async () => {
        const fields = new FormData(form);
        const name = String(fields.get('name') ?? '').trim();
        const color = String(fields.get('color') ?? '');

        if (name.length < 2 || name.length > 50) {
          this.error.set(
            'Enter a priority name between 2 and 50 characters.',
          );
          return;
        }

        if (
          this.priorities().some(
            (priority) =>
              priority.name.toLowerCase() === name.toLowerCase(),
          )
        ) {
          this.error.set(
            'A priority with that name already exists in this project.',
          );
          return;
        }

        const created = await this.post<NamedItem>(
          '/task-priorities',
          { name, color },
        );

        this.priorities.update((priorities) => [
          ...priorities,
          created,
        ]);

        this.showPriorityForm.set(false);
        this.notice.set(`${created.name} priority was created.`);
      },
    );
  }

  // ---------------------------------------------------------
  // WORKFLOW STATUSES
  // ---------------------------------------------------------

  startCreateStatus(): void {
    this.editingStatus.set(null);
    this.error.set('');
    this.notice.set('');
    this.showWorkflowForm.set(false);
    this.showStatusForm.set(true);
  }

  startEditStatus(status: TaskStatus): void {
    this.editingStatus.set(status);
    this.error.set('');
    this.notice.set('');
    this.showWorkflowForm.set(false);
    this.showStatusForm.set(true);
  }

  cancelStatusForm(): void {
    this.editingStatus.set(null);
    this.error.set('');
    this.showStatusForm.set(false);
  }

  statusCategoryLabel(category: string): string {
    switch (category) {
      case 'ToDo':
        return 'To do';
      case 'InProgress':
        return 'In progress';
      case 'Done':
        return 'Done';
      case 'Cancelled':
        return 'Cancelled';
      default:
        return category;
    }
  }

  private sortStatuses(statuses: TaskStatus[]): TaskStatus[] {
    return [...statuses].sort(
      (left, right) =>
        left.sortOrder - right.sortOrder ||
        left.name.localeCompare(right.name) ||
        left.id.localeCompare(right.id),
    );
  }

  saveStatus(
    event: Event,
    form: HTMLFormElement,
  ): Promise<void> {
    event.preventDefault();
    const editing = this.editingStatus();

    return this.run(
      editing
        ? 'Could not update the status.'
        : 'Could not create the status.',
      async () => {
        const fields = new FormData(form);
        const name = String(fields.get('name') ?? '').trim();
        const category = String(fields.get('category') ?? '');
        const sortOrder = Number(fields.get('sortOrder'));

        if (name.length < 2 || name.length > 50) {
          this.error.set(
            'Enter a status name between 2 and 50 characters.',
          );
          return;
        }

        if (
          !Number.isInteger(sortOrder) ||
          sortOrder < 0 ||
          sortOrder > 1000
        ) {
          this.error.set(
            'Enter a whole sort order between 0 and 1000.',
          );
          return;
        }

        if (
          this.statuses().some(
            (status) =>
              status.id !== editing?.id &&
              status.name.toLowerCase() === name.toLowerCase(),
          )
        ) {
          this.error.set(
            'A status with that name already exists in this project.',
          );
          return;
        }

        const saved = editing
          ? await firstValueFrom(
              this.http.put<TaskStatus>(
                `${this.baseUrl}/task-statuses/${editing.id}`,
                { name, category, sortOrder },
                this.options,
              ),
            )
          : await this.post<TaskStatus>('/task-statuses', {
              name,
              category,
              sortOrder,
            });

        // The backend shifts neighbouring statuses when inserting or
        // moving one, so reload this list to show the exact saved order
        // immediately instead of appending the status at the end.
        const statuses = await this.get<TaskStatus[]>('/task-statuses');
        this.statuses.set(this.sortStatuses(statuses));

        this.editingStatus.set(null);
        form.reset();
        this.notice.set(
          editing
            ? `${saved.name} status was updated.`
            : `${saved.name} status was created.`,
        );
      },
    );
  }

  // ---------------------------------------------------------
  // DRAG AND DROP
  // ---------------------------------------------------------

  readonly draggedTaskId = signal<string | null>(null);

  readonly canDragTasks = computed(
    () =>
      !this.busy() &&
      !this.showForm() &&
      !this.showPriorityForm() &&
      !this.showStatusForm(),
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

  allowTaskDrop(event: DragEvent, statusId: string): void {
    if (
      !this.draggedTaskId() ||
      !this.canDragTasks() ||
      !this.filterStatuses().some(
        (status) => status.id === statusId,
      )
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

    if (!taskId || !this.canDragTasks()) {
      return;
    }

    event.preventDefault();
    this.draggedTaskId.set(null);

    const task = this.tasks().find(
      (item) => item.id === taskId,
    );

    if (task) {
      void this.updateTaskStatus(task, statusId);
    }
  }

  // ---------------------------------------------------------
  // TASK WATCHERS
  // ---------------------------------------------------------

  openWatchers(task: ProjectTask): void {
    this.assigneeTaskId.set(null);

    this.watcherTaskId.update((current) =>
      current === task.id ? null : task.id,
    );
  }

  closeWatchers(): void {
    this.watcherTaskId.set(null);
  }

  // ---------------------------------------------------------
  // ASSIGNEE / MILESTONE HELPERS
  // ---------------------------------------------------------

  milestoneName(milestoneId: string): string {
    return (
      this.milestones().find(
        (milestone) => milestone.id === milestoneId,
      )?.name ?? 'Milestone unavailable'
    );
  }

  taskTitle(taskId: string): string {
    return this.tasks().find(task => task.id === taskId)?.title ?? 'Task';
  }

  statusName(statusId: string): string {
    return (
      this.statuses().find(
        (status) => status.id === statusId,
      )?.name ?? 'Unknown'
    );
  }

  // ---------------------------------------------------------
  // HTTP HELPERS
  // ---------------------------------------------------------

  private get baseUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }

  private get options() {
    return {
      headers: {
        Authorization: `Bearer ${this.accessToken()}`,
      },
    };
  }

  private get<T>(path: string): Promise<T> {
    return firstValueFrom(
      this.http.get<T>(this.baseUrl + path, this.options),
    );
  }

  private post<T>(path: string, body: object): Promise<T> {
    return firstValueFrom(
      this.http.post<T>(
        this.baseUrl + path,
        body,
        this.options,
      ),
    );
  }

  // ---------------------------------------------------------
  // INITIALIZATION AND LOADING
  // ---------------------------------------------------------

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
      this.error.set(
        this.requestError(error, 'Could not load tasks.'),
      );
    } finally {
      this.loading.set(false);
    }
  }

  private async fetchData(): Promise<void> {
    const [
      tasks,
      phases,
      milestones,
      statuses,
      priorities,
      labels,
      dependencies,
      customFields,
      transitions,
      boards,
      savedViews,
    ] = await Promise.all([
      this.get<ProjectTask[]>('/tasks'),
      this.get<Phase[]>('/phases'),
      this.get<Milestone[]>('/milestones'),
      this.get<TaskStatus[]>('/task-statuses'),
      this.get<NamedItem[]>('/task-priorities'),
      this.get<LabelItem[]>('/labels'),
      this.get<TaskDependency[]>('/task-dependencies'),
      this.get<CustomFieldDefinition[]>('/custom-fields'),
      this.get<WorkflowTransition[]>('/workflow-transitions'),
      this.get<Board[]>('/boards'),
      this.get<SavedView[]>('/saved-views'),
    ]);

    this.tasks.set(tasks);
    this.phases.set(phases);
    this.milestones.set(milestones);
    this.statuses.set(this.sortStatuses(statuses));
    this.priorities.set(priorities);
    this.labels.set(labels);
    this.dependencies.set(dependencies);
    this.customFields.set(customFields);
    this.transitions.set(transitions);
    this.boards.set(boards);
    this.savedViews.set(savedViews);
    if (!this.selectedBoardId() && boards.length) {
      this.selectedBoardId.set(boards[0].id);
      await this.loadBoard(boards[0].id);
    }
    this.loaded.set(true);
  }

  // ---------------------------------------------------------
  // AUTOMATIC TASK SETUP
  // ---------------------------------------------------------

  setup(): Promise<void> {
    return this.run(
      'Could not set up tasks.',
      async () => {
        await this.fetchData();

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
          await this.post('/task-priorities', {
            name: 'Normal',
            color: '#64748b',
          });
        }

        await this.fetchData();
        this.notice.set('Task setup is ready.');
      },
    );
  }

  // ---------------------------------------------------------
  // OPEN AND CLOSE TASK FORMS
  // ---------------------------------------------------------

  startCreate(): void {
    this.editingTask.set(null);
    this.newTaskMilestoneId.set('');
    this.editingMilestoneId.set('');

    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  startEdit(task: ProjectTask): void {
    this.editingTask.set(task);

    // Preselect the task's existing milestone.
    this.editingMilestoneId.set(task.milestoneId);

    this.newTaskMilestoneId.set('');

    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  cancelForm(): void {
    this.showForm.set(false);
    this.editingTask.set(null);

    this.newTaskMilestoneId.set('');
    this.editingMilestoneId.set('');

    this.error.set('');
  }

  // ---------------------------------------------------------
  // CREATE AND UPDATE TASKS
  // ---------------------------------------------------------

  saveTask(
    event: Event,
    form: HTMLFormElement,
  ): Promise<void> {
    event.preventDefault();

    const editing = this.editingTask();

    const fallback = editing
      ? 'Could not update the task.'
      : 'Could not create the task.';

    return this.run(fallback, async () => {
      const fields = new FormData(form);

      const title = String(
        fields.get('title') ?? '',
      ).trim();

      const description = String(
        fields.get('description') ?? '',
      ).trim();

      if (title.length < 2) {
        this.error.set(
          'Enter a task title with at least two characters.',
        );
        return;
      }

      const priorityId = String(
        fields.get('priorityId') ?? '',
      );

      if (
        !this.priorities().some(
          (priority) => priority.id === priorityId,
        )
      ) {
        this.error.set('Select a valid task priority.');
        return;
      }

      // -----------------------------------------------------
      // UPDATE EXISTING TASK
      // -----------------------------------------------------

      if (editing) {
        const statusId = String(
          fields.get('statusId') ?? '',
        );

        if (
          !this.filterStatuses().some(
            (status) => status.id === statusId,
          )
        ) {
          this.error.set('Select a valid task status.');
          return;
        }

        const milestone = this.editingMilestone();

        if (!milestone) {
          this.error.set(
            'Please select a valid milestone.',
          );
          return;
        }

        const phase = this.editingMilestonePhase();

        if (!phase) {
          this.error.set(
            'The selected milestone does not have a valid phase.',
          );
          return;
        }

        const dueDate = String(
          fields.get('dueDate') ?? '',
        );

        const allowedDates = this.editingTaskDates();

        if (
          !allowedDates ||
          !dueDate ||
          dueDate < allowedDates.startDate ||
          dueDate > allowedDates.dueDate
        ) {
          this.error.set(
            'Choose a due date within the selected milestone date range.',
          );
          return;
        }

        const payload: TaskFields = {
          title,
          description,
          phaseId: phase.id,
          milestoneId: milestone.id,
          statusId,
          priorityId,
          startDate: phase.startDate,
          dueDate,
          estimate: editing.estimate,
          sortKey: editing.sortKey,
        };

        const updated = await firstValueFrom(
          this.http.put<ProjectTask>(
            `${this.baseUrl}/tasks/${editing.id}`,
            payload,
            this.options,
          ),
        );

        this.tasks.update((tasks) =>
          tasks.map((task) =>
            task.id === updated.id ? updated : task,
          ),
        );

        this.notice.set('Task updated.');
      } else {
        // ---------------------------------------------------
        // CREATE NEW TASK
        // ---------------------------------------------------

        const milestone = this.newTaskMilestone();

        if (!milestone) {
          this.error.set(
            'Please select a milestone before creating the task.',
          );
          return;
        }

        const phase = this.phases().find(
          (item) => item.id === milestone.phaseId,
        );

        if (!phase) {
          this.error.set(
            'The selected milestone does not have a valid phase.',
          );
          return;
        }

        const status = this.todoStatus();

        if (!status) {
          this.error.set(
            'Task setup is incomplete. Please configure task statuses first.',
          );
          return;
        }

        const dueDate = String(
          fields.get('dueDate') ?? '',
        );

        const allowedDates = this.newTaskDates();

        if (
          !allowedDates ||
          !dueDate ||
          dueDate < allowedDates.startDate ||
          dueDate > allowedDates.dueDate
        ) {
          this.error.set(
            'Choose a due date within the selected milestone date range.',
          );
          return;
        }

        const created = await this.post<ProjectTask>(
          '/tasks',
          {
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
          },
        );

        this.tasks.update((tasks) => [
          ...tasks,
          created,
        ]);

        this.notice.set('Task created.');
      }

      this.showForm.set(false);
      this.editingTask.set(null);

      this.newTaskMilestoneId.set('');
      this.editingMilestoneId.set('');
    });
  }

  // ---------------------------------------------------------
  // TASK STATUS ACTIONS
  // ---------------------------------------------------------

  approvalLabel(task: ProjectTask): string {
    switch (task.approvalStage) {
      case 'TeamLeadReview': return 'Waiting: Team Lead approval';
      case 'ProjectManagerReview': return 'Waiting: Project Manager approval';
      case 'AdminOwnerReview': return 'Waiting: Admin/Owner confirmation';
      case 'Confirmed': return 'Confirmed';
      case 'SentBack': return 'Sent back';
      default: return 'Not submitted';
    }
  }

  submitForApproval(task: ProjectTask): Promise<void> {
    const comment = window.prompt('What did you do? Write it for Team Lead / Project Manager / Admin approval:') ?? '';
    if (!comment.trim()) return Promise.resolve();
    return this.run('Could not submit the task for approval.', async () => {
      const updated = await this.post<ProjectTask>(`/tasks/${task.id}/approval/submit`, { comment });
      this.tasks.update((tasks) => tasks.map((item) => item.id === task.id ? { ...item, ...updated } : item));
      this.notice.set('Task submitted. The next reviewer was notified.');
    });
  }

  approveTask(task: ProjectTask): Promise<void> {
    return this.run('Could not approve the task.', async () => {
      const updated = await this.post<ProjectTask>(`/tasks/${task.id}/approval/approve`, { comment: '' });
      this.tasks.update((tasks) => tasks.map((item) => item.id === task.id ? { ...item, ...updated } : item));
      this.notice.set(updated.approvalStage === 'Confirmed' ? 'Task confirmed.' : 'Approved. Sent to the next reviewer.');
    });
  }

  sendBackTask(task: ProjectTask): Promise<void> {
    const comment = window.prompt('Why are you sending this task back?') ?? '';
    if (!comment.trim()) return Promise.resolve();
    return this.run('Could not send the task back.', async () => {
      const updated = await this.post<ProjectTask>(`/tasks/${task.id}/approval/send-back`, { comment });
      this.tasks.update((tasks) => tasks.map((item) => item.id === task.id ? { ...item, ...updated } : item));
      this.notice.set('Task sent back to the member.');
    });
  }

  markDone(task: ProjectTask): Promise<void> {
    const done = this.doneStatus();

    return done
      ? this.updateTaskStatus(task, done.id)
      : Promise.resolve();
  }

  moveTask(
    task: ProjectTask,
    select: HTMLSelectElement,
  ): void {
    const statusId = select.value;

    select.value = task.statusId;

    void this.updateTaskStatus(task, statusId);
  }

  private updateTaskStatus(
    task: ProjectTask,
    statusId: string,
  ): Promise<void> {
    if (
      statusId === task.statusId ||
      this.showForm()
    ) {
      return Promise.resolve();
    }

    return this.run(
      'Could not update the task status.',
      async () => {
        const status = this.filterStatuses().find(
          (item) => item.id === statusId,
        );

        if (!status) {
          this.error.set('Select a valid task status.');
          return;
        }

        const { id, ...fields } = task;

        // Members update assigned-task status through the
        // restricted progress endpoint, not full task editing.
        const updated = await firstValueFrom(
          this.canManageTasks()
            ? this.http.put<ProjectTask>(
                `${this.baseUrl}/tasks/${id}`,
                { ...fields, statusId },
                this.options,
              )
            : this.http.patch<ProjectTask>(
                `${this.baseUrl}/tasks/${id}/progress`,
                { statusId },
                this.options,
              ),
        );

        this.tasks.update((tasks) =>
          tasks.map((item) =>
            item.id === id ? updated : item,
          ),
        );

        this.notice.set(
          `Task moved to ${status.name}.`,
        );
      },
    );
  }

  // ---------------------------------------------------------
  // LABELS, DEPENDENCIES, CUSTOM FIELDS
  // ---------------------------------------------------------

  openCollaboration(task: ProjectTask, tab: 'labels' | 'dependencies' | 'custom-fields' = 'labels'): void {
    this.collaborationTaskId.set(task.id);
    this.collaborationTab.set(tab);
    void this.loadCollaboration(task.id);
  }

  async loadCollaboration(taskId: string): Promise<void> {
    try {
      const [taskLabels, customFieldValues] = await Promise.all([
        this.get<TaskLabel[]>(`/tasks/${taskId}/labels`),
        this.get<CustomFieldValue[]>(`/tasks/${taskId}/custom-fields`),
      ]);
      this.taskLabels.set(taskLabels);
      this.customFieldValues.set(customFieldValues);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load task collaboration settings.'));
    }
  }

  createLabel(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    return this.run('Could not create the label.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const color = String(fields.get('color') ?? '#808080');
      if (name.length < 2) {
        this.error.set('Enter a label name with at least two characters.');
        return;
      }
      const created = await this.post<LabelItem>('/labels', { name, color });
      this.labels.update(items => [...items, created]);
      this.notice.set(`${created.name} label was created.`);
    });
  }

  toggleTaskLabel(taskId: string, labelId: string): Promise<void> {
    const assigned = this.taskLabels().some(item => item.labelId === labelId);
    return this.run(assigned ? 'Could not remove the label.' : 'Could not attach the label.', async () => {
      if (assigned) {
        await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/tasks/${taskId}/labels/${labelId}`, this.options));
      } else {
        await firstValueFrom(this.http.post<TaskLabel>(`${this.baseUrl}/tasks/${taskId}/labels/${labelId}`, {}, this.options));
      }
      await this.loadCollaboration(taskId);
      this.notice.set(assigned ? 'Label removed.' : 'Label attached.');
    });
  }

  createDependency(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    return this.run('Could not create the dependency.', async () => {
      const fields = new FormData(form);
      const predecessorTaskId = String(fields.get('predecessorTaskId') ?? '');
      const successorTaskId = String(fields.get('successorTaskId') ?? '');
      const type = String(fields.get('type') ?? 'FinishToStart');
      const lagMinutes = Number(fields.get('lagMinutes') ?? 0);
      if (!predecessorTaskId || !successorTaskId) {
        this.error.set('Select both tasks.');
        return;
      }
      if (predecessorTaskId === successorTaskId) {
        this.error.set('A task cannot depend on itself.');
        return;
      }
      const created = await this.post<TaskDependency>('/task-dependencies', {
        predecessorTaskId,
        successorTaskId,
        type,
        lagMinutes,
      });
      this.dependencies.update(items => [...items, created]);
      this.notice.set('Task dependency was created.');
    });
  }

  deleteDependency(dependency: TaskDependency): Promise<void> {
    return this.run('Could not remove the dependency.', async () => {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/task-dependencies/${dependency.id}`, this.options));
      this.dependencies.update(items => items.filter(item => item.id !== dependency.id));
      this.notice.set('Dependency removed.');
    });
  }

  createCustomField(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    return this.run('Could not create the custom field.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const fieldType = String(fields.get('fieldType') ?? 'Text');
      const options = String(fields.get('options') ?? '[]');
      const isRequired = fields.has('isRequired');
      if (name.length < 2) {
        this.error.set('Enter a custom field name.');
        return;
      }
      const created = await this.post<CustomFieldDefinition>('/custom-fields', { name, fieldType, options, isRequired });
      this.customFields.update(items => [...items, created]);
      this.notice.set(`${created.name} custom field was created.`);
    });
  }

  setCustomField(taskId: string, definitionId: string, value: string): Promise<void> {
    return this.run('Could not save the custom field value.', async () => {
      await firstValueFrom(this.http.put<CustomFieldValue>(
        `${this.baseUrl}/tasks/${taskId}/custom-fields`,
        { fieldDefinitionId: definitionId, value },
        this.options,
      ));
      await this.loadCollaboration(taskId);
      this.notice.set('Custom field saved.');
    });
  }

  customFieldValue(definitionId: string): string {
    return this.customFieldValues().find(item => item.fieldDefinitionId === definitionId)?.value ?? '';
  }

  isLabelAssigned(labelId: string): boolean {
    return this.taskLabels().some(item => item.labelId === labelId);
  }

  // ---------------------------------------------------------
  // WORKFLOW, BOARDS, AND SAVED VIEWS
  // ---------------------------------------------------------

  deleteStatus(status: TaskStatus): Promise<void> {
    if (
      !window.confirm(
        `Delete the "${status.name}" workflow status? This cannot be undone.`,
      )
    ) {
      return Promise.resolve();
    }

    return this.run('Could not delete the status.', async () => {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/task-statuses/${status.id}`, this.options));
      this.statuses.update(items =>
        this.sortStatuses(items.filter(item => item.id !== status.id)),
      );
      if (this.editingStatus()?.id === status.id) {
        this.editingStatus.set(null);
      }
      this.notice.set(`${status.name} status was deleted.`);
    });
  }

  deletePriority(priority: NamedItem): Promise<void> {
    return this.run('Could not delete the priority.', async () => {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/task-priorities/${priority.id}`, this.options));
      this.priorities.update(items => items.filter(item => item.id !== priority.id));
      this.notice.set(`${priority.name} priority was deleted.`);
    });
  }

  createTransition(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    return this.run('Could not create the workflow rule.', async () => {
      const fields = new FormData(form);
      const fromStatusId = String(fields.get('fromStatusId') ?? '');
      const toStatusId = String(fields.get('toStatusId') ?? '');
      const conditions = String(fields.get('conditions') ?? '').trim();
      if (!fromStatusId || !toStatusId) {
        this.error.set('Select source and destination statuses.');
        return;
      }
      if (fromStatusId === toStatusId) {
        this.error.set('Choose two different statuses.');
        return;
      }
      const created = await this.post<WorkflowTransition>('/workflow-transitions', {
        fromStatusId,
        toStatusId,
        conditions,
      });
      this.transitions.update(items => [...items, created]);
      this.notice.set('Workflow transition was created.');
    });
  }

  deleteTransition(transition: WorkflowTransition): Promise<void> {
    return this.run('Could not delete the workflow rule.', async () => {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/workflow-transitions/${transition.id}`, this.options));
      this.transitions.update(items => items.filter(item => item.id !== transition.id));
      this.notice.set('Workflow transition was removed.');
    });
  }

  deleteBoard(board: Board): Promise<void> {
    return this.run('Could not delete the board.', async () => {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/boards/${board.id}`, this.options));
      this.boards.update(items => items.filter(item => item.id !== board.id));
      if (this.selectedBoardId() === board.id) {
        this.selectedBoardId.set('');
        this.boardColumns.set([]);
        this.boardTasks.set([]);
      }
      this.notice.set(`${board.name} board was deleted.`);
    });
  }

  removeBoardTask(card: BoardTask): Promise<void> {
    const boardId = this.selectedBoardId();
    return this.run('Could not remove the card.', async () => {
      await firstValueFrom(this.http.delete<void>(
        `${this.baseUrl}/boards/${boardId}/tasks/${card.taskId}`,
        this.options,
      ));
      await this.loadBoard(boardId);
      this.notice.set('Card removed from the board.');
    });
  }

  createBoard(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    return this.run('Could not create the board.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const boardType = String(fields.get('boardType') ?? 'Kanban');
      if (name.length < 2) {
        this.error.set('Enter a board name.');
        return;
      }
      const created = await this.post<Board>('/boards', { name, boardType });
      this.boards.update(items => [...items, created]);
      this.selectedBoardId.set(created.id);
      await this.loadBoard(created.id);
      this.notice.set(`${created.name} board was created.`);
    });
  }

  async loadBoard(boardId: string): Promise<void> {
    this.selectedBoardId.set(boardId);
    if (!boardId) {
      this.boardColumns.set([]);
      this.boardTasks.set([]);
      return;
    }
    try {
      const [columns, cards] = await Promise.all([
        this.get<BoardColumn[]>(`/boards/${boardId}/columns`),
        this.get<BoardTask[]>(`/boards/${boardId}/tasks`),
      ]);
      this.boardColumns.set(columns);
      this.boardTasks.set(cards);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load board columns.'));
    }
  }

  createBoardColumn(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    const boardId = this.selectedBoardId();
    if (!boardId) {
      this.error.set('Create or select a board first.');
      return Promise.resolve();
    }
    return this.run('Could not create the board column.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const statusId = String(fields.get('statusId') ?? '');
      const sortOrder = Number(fields.get('sortOrder') ?? 0);
      const wipLimit = Number(fields.get('wipLimit') ?? 0);
      if (!name || !statusId) {
        this.error.set('Enter a column name and status.');
        return;
      }
      await this.post<BoardColumn>(`/boards/${boardId}/columns`, { name, statusId, sortOrder, wipLimit });
      await this.loadBoard(boardId);
      this.notice.set(`${name} column was created.`);
    });
  }

  addBoardTask(taskId: string, columnId: string): Promise<void> {
    const boardId = this.selectedBoardId();
    if (!boardId || !taskId || !columnId) return Promise.resolve();
    return this.run('Could not add the card.', async () => {
      await this.post<BoardTask>(`/boards/${boardId}/tasks`, { taskId, columnId, rank: '' });
      await this.loadBoard(boardId);
      this.notice.set('Task added to the board.');
    });
  }

  moveBoardTask(taskId: string, columnId: string): Promise<void> {
    const boardId = this.selectedBoardId();
    if (!boardId || !taskId || !columnId) return Promise.resolve();
    return this.run('Could not move the card.', async () => {
      await firstValueFrom(this.http.put<BoardTask>(`${this.baseUrl}/boards/${boardId}/tasks/${taskId}/move`, { columnId, rank: '' }, this.options));
      await this.loadBoard(boardId);
      this.notice.set('Card moved.');
    });
  }

  saveView(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    return this.run('Could not save the view.', async () => {
      const fields = new FormData(form);
      const name = String(fields.get('name') ?? '').trim();
      const viewType = String(fields.get('viewType') ?? 'Board');
      const isShared = fields.has('isShared');
      if (name.length < 2) {
        this.error.set('Enter a view name.');
        return;
      }
      const filterJson = JSON.stringify({
        search: this.searchText(),
        statusId: this.statusFilter(),
        overdueOnly: this.overdueOnly(),
        sortOrder: this.sortOrder(),
      });
      const created = await this.post<SavedView>('/saved-views', { name, viewType, filterJson, isShared });
      this.savedViews.update(items => [...items, created]);
      this.notice.set(`${created.name} view was saved.`);
    });
  }

  applySavedView(view: SavedView): void {
    try {
      const filter = JSON.parse(view.filterJson) as {
        search?: string;
        statusId?: string;
        overdueOnly?: boolean;
        sortOrder?: 'default' | 'dueDate' | 'title';
      };
      this.searchText.set(filter.search ?? '');
      this.statusFilter.set(filter.statusId ?? '');
      this.overdueOnly.set(filter.overdueOnly ?? false);
      this.sortOrder.set(filter.sortOrder ?? 'default');
      this.viewMode.set(view.viewType === 'Board' ? 'board' : 'list');
      this.notice.set(`${view.name} view was applied.`);
    } catch {
      this.error.set('The saved view contains invalid filter data.');
    }
  }

  deleteSavedView(view: SavedView): Promise<void> {
    return this.run('Could not delete the saved view.', async () => {
      await firstValueFrom(this.http.delete<void>(`${this.baseUrl}/saved-views/${view.id}`, this.options));
      this.savedViews.update(items => items.filter(item => item.id !== view.id));
      this.notice.set(`${view.name} view was deleted.`);
    });
  }

  // ---------------------------------------------------------
  // DELETE TASK
  // ---------------------------------------------------------

  deleteTask(task: ProjectTask): Promise<void> {
    if (this.busy() || this.showForm()) {
      return Promise.resolve();
    }

    const confirmed = window.confirm(
      `Delete "${task.title}"?`,
    );

    if (!confirmed) {
      return Promise.resolve();
    }

    return this.run(
      'Could not delete the task.',
      async () => {
        await firstValueFrom(
          this.http.delete<void>(
            `${this.baseUrl}/tasks/${task.id}`,
            this.options,
          ),
        );

        this.tasks.update((tasks) =>
          tasks.filter((item) => item.id !== task.id),
        );

        this.notice.set('Task deleted.');
      },
    );
  }

  // ---------------------------------------------------------
  // COMMON REQUEST HANDLING
  // ---------------------------------------------------------

  private async run(
    fallback: string,
    action: () => Promise<void>,
  ): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.busy.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await action();
    } catch (error) {
      this.error.set(
        this.requestError(error, fallback),
      );
    } finally {
      this.busy.set(false);
    }
  }

  private requestError(
    error: unknown,
    fallback: string,
  ): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 401) {
        return 'Please sign out and sign in again.';
      }

      if (error.status === 403) {
        return 'Your account lacks permission for this action.';
      }

      if (typeof error.error?.message === 'string') {
        return error.error.message;
      }

      if (error.status) {
        return `${fallback} The API returned HTTP ${error.status}.`;
      }
    }

    return fallback;
  }
}
