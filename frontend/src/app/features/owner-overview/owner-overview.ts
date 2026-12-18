import { DecimalPipe } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface Project {
  id: string;
  organizationId: string;
  name: string;
  key: string;
  status: string;
  startDate: string;
  dueDate: string;
  endDate: string;
  ownerId: string;
}

interface OrganizationMember {
  id: string;
  userId: string;
  fullName: string;
  email: string;
  status: string;
  joinedAt: string;
  roleName: string;
}

interface ProjectTask {
  id: string;
  projectId: string;
  phaseId: string;
  milestoneId: string;
  parentTaskId: string;
  statusId: string;
  priorityId: string;
  reporterId: string;
  title: string;
  description: string;
  startDate: string;
  dueDate: string;
  estimate: number;
  sortKey: string;
  isParentTask: boolean;
}

interface TaskStatus {
  id: string;
  projectId: string;
  name: string;
  category: string;
  sortOrder: number;
}

interface DashboardTask {
  task: ProjectTask;
  project: Project;
  category: string;
}

interface StatusRow {
  label: string;
  count: number;
  percentage: number;
  color: string;
  colorClass?: string;
}

interface ProjectOverviewRow {
  project: Project;
  taskCount: number;
  progress: number;
}

interface OverdueTaskRow {
  task: ProjectTask;
  project: Project;
  daysOverdue: number;
}

interface AtRiskProjectRow {
  project: Project;
  reason: string;
  overdueTaskCount: number;
  progress: number;
}

@Component({
  selector: 'app-owner-overview',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './owner-overview.html',
  styleUrl: './owner-overview.css',
})
export class OwnerOverview implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly accessToken = input.required<string>();

  readonly loading = signal(true);
  readonly error = signal('');
  readonly warning = signal('');

  readonly projects = signal<Project[]>([]);
  readonly members = signal<OrganizationMember[]>([]);
  readonly dashboardTasks = signal<DashboardTask[]>([]);

  readonly failedProjectLoads = signal(0);

  async ngOnInit(): Promise<void> {
    await this.loadDashboard();
  }

  private get headers(): HttpHeaders {
    return new HttpHeaders({
      Authorization: `Bearer ${this.accessToken()}`,
    });
  }
formatProjectStatus(status: string): string {
  const normalized = this.normalize(status);

  const labels: Record<string, string> = {
    active: 'Active',
    onhold: 'On Hold',
    completed: 'Completed',
    archived: 'Archived',
  };

  return labels[normalized] ?? status;
}

projectStatusClass(status: string): string {
  const normalized = this.normalize(status);

  const classes: Record<string, string> = {
    active: 'status-active',
    onhold: 'status-hold',
    completed: 'status-completed',
    archived: 'status-archived',
  };

  return classes[normalized] ?? 'status-archived';
}
  async loadDashboard(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    this.warning.set('');
    this.failedProjectLoads.set(0);

    try {
      const organizationId = this.organizationId();

      const [projects, members] = await Promise.all([
        firstValueFrom(
          this.http.get<Project[]>(
            `/api/organizations/${organizationId}/projects`,
            { headers: this.headers },
          ),
        ),
        firstValueFrom(
          this.http.get<OrganizationMember[]>(
            `/api/organizations/${organizationId}/members`,
            { headers: this.headers },
          ),
        ),
      ]);

      this.projects.set(projects);
      this.members.set(members);

      if (projects.length === 0) {
        this.dashboardTasks.set([]);
        return;
      }

      const results = await Promise.allSettled(
        projects.map(project =>
          this.loadProjectTasks(organizationId, project),
        ),
      );

      const successfulResults: DashboardTask[] = [];
      let failedLoads = 0;

      for (const result of results) {
        if (result.status === 'fulfilled') {
          successfulResults.push(...result.value);
        } else {
          failedLoads++;
        }
      }

      this.dashboardTasks.set(successfulResults);
      this.failedProjectLoads.set(failedLoads);

      if (failedLoads > 0) {
        this.warning.set(
          `Task information could not be loaded for ${failedLoads} project(s). Task statistics and progress may be incomplete.`,
        );
      }
    } catch {
      this.error.set(
        'The organization overview could not be loaded. Check your access and try again.',
      );
    } finally {
      this.loading.set(false);
    }
  }

  private async loadProjectTasks(
    organizationId: string,
    project: Project,
  ): Promise<DashboardTask[]> {
    const baseUrl =
      `/api/organizations/${organizationId}/projects/${project.id}`;

    const [tasks, statuses] = await Promise.all([
      firstValueFrom(
        this.http.get<ProjectTask[]>(`${baseUrl}/tasks`, {
          headers: this.headers,
        }),
      ),
      firstValueFrom(
        this.http.get<TaskStatus[]>(`${baseUrl}/task-statuses`, {
          headers: this.headers,
        }),
      ),
    ]);

    const statusById = new Map(
      statuses.map(status => [
        status.id,
        this.normalize(status.category),
      ]),
    );

    return tasks.map(task => ({
      task,
      project,
      category: statusById.get(task.statusId) ?? 'unknown',
    }));
  }

  private normalize(value: string): string {
    return (value ?? '').toLowerCase().replace(/[\s_-]/g, '');
  }

  private get topLevelTasks(): DashboardTask[] {
    return this.dashboardTasks().filter(({ task }) =>
      task.isParentTask || task.parentTaskId === task.id,
    );
  }

  get totalProjects(): number {
    return this.projects().length;
  }

  get activeProjects(): number {
    return this.projects().filter(
      project => this.normalize(project.status) === 'active',
    ).length;
  }

  get activeMembers(): number {
    return this.members().filter(
      member => this.normalize(member.status) === 'active',
    ).length;
  }

  get totalTasks(): number {
    return this.topLevelTasks.length;
  }

  get completedTasks(): number {
    return this.topLevelTasks.filter(
      item => item.category === 'done',
    ).length;
  }

  get taskCompletionPercentage(): number {
    const includedTasks = this.topLevelTasks.filter(item =>
      ['todo', 'inprogress', 'done'].includes(item.category),
    );

    if (includedTasks.length === 0) return 0;

    return Math.round(
      (this.completedTasks / includedTasks.length) * 100,
    );
  }

  get completedProjects(): number {
    return this.projects().filter(
      project => this.normalize(project.status) === 'completed',
    ).length;
  }

  get projectStatusRows(): StatusRow[] {
    const statuses = [
      { label: 'Active', key: 'active', color: '#818cf8' },
      { label: 'On hold', key: 'onhold', color: '#fbbf24' },
      { label: 'Completed', key: 'completed', color: '#4ade80' },
      { label: 'Archived', key: 'archived', color: '#64748b' },
    ];

    return statuses.map(status => {
      const count = this.projects().filter(
        project => this.normalize(project.status) === status.key,
      ).length;

      return {
        label: status.label,
        count,
        color: status.color,
        percentage: this.totalProjects
          ? (count / this.totalProjects) * 100
          : 0,
      };
    });
  }

  get projectDonutBackground(): string {
    let current = 0;
    const stops: string[] = [];

    for (const item of this.projectStatusRows) {
      if (item.percentage <= 0) continue;

      const start = current;
      current += item.percentage;

      stops.push(
        `${item.color} ${start}% ${current}%`,
      );
    }

    if (current < 100) {
      stops.push(`#263449 ${current}% 100%`);
    }

    return `conic-gradient(${stops.join(', ')})`;
  }

  get taskStatusRows(): StatusRow[] {
    const statuses = [
      { label: 'To Do', key: 'todo', color: '#94a3b8', colorClass: 'fill-muted' },
      { label: 'In Progress', key: 'inprogress', color: '#60a5fa', colorClass: 'fill-blue' },
      { label: 'Done', key: 'done', color: '#4ade80', colorClass: 'fill-green' },
      { label: 'Cancelled', key: 'cancelled', color: '#fbbf24', colorClass: 'fill-orange' },
    ];

    const total = this.topLevelTasks.filter(item =>
      statuses.some(status => item.category === status.key),
    ).length;

    return statuses.map(status => {
      const count = this.topLevelTasks.filter(
        item => item.category === status.key,
      ).length;

      return {
        label: status.label,
        count,
        color: status.color,
        colorClass: status.colorClass,
        percentage: total ? (count / total) * 100 : 0,
      };
    });
  }

  get overdueTaskItems(): OverdueTaskRow[] {
    const today = this.localDateString();

    return this.topLevelTasks
      .filter(({ task, category }) =>
        !['done', 'cancelled'].includes(category) &&
        this.isValidDate(task.dueDate) &&
        task.dueDate < today,
      )
      .map(({ task, project }) => ({
        task,
        project,
        daysOverdue: this.daysBetween(task.dueDate, today),
      }))
      .sort((a, b) => b.daysOverdue - a.daysOverdue);
  }

  get overdueTasks(): number {
    return this.overdueTaskItems.length;
  }

  get atRiskProjectItems(): AtRiskProjectRow[] {
    const today = this.localDateString();

    return this.projects()
      .filter(project => {
        const status = this.normalize(project.status);
        return status === 'active' || status === 'onhold';
      })
      .map(project => {
        const projectTasks = this.topLevelTasks.filter(
          item => item.project.id === project.id,
        );

        const overdueTaskCount = projectTasks.filter(
          ({ task, category }) =>
            !['done', 'cancelled'].includes(category) &&
            this.isValidDate(task.dueDate) &&
            task.dueDate < today,
        ).length;

        const projectPastDue =
          this.isValidDate(project.dueDate) &&
          project.dueDate < today;

        let reason = '';

        if (projectPastDue && overdueTaskCount > 0) {
          reason = `Project deadline passed · ${overdueTaskCount} overdue task(s)`;
        } else if (projectPastDue) {
          reason = 'Project deadline has passed';
        } else if (overdueTaskCount > 0) {
          reason = `${overdueTaskCount} overdue task(s)`;
        }

        return {
          project,
          reason,
          overdueTaskCount,
          progress: this.getProjectProgress(project.id),
        };
      })
      .filter(item => item.reason !== '')
      .sort((a, b) =>
        b.overdueTaskCount - a.overdueTaskCount,
      );
  }

  get atRiskProjects(): number {
    return this.atRiskProjectItems.length;
  }

  get projectOverviewRows(): ProjectOverviewRow[] {
    return this.projects()
      .map(project => ({
        project,
        taskCount: this.topLevelTasks.filter(
          item => item.project.id === project.id,
        ).length,
        progress: this.getProjectProgress(project.id),
      }))
      .sort((a, b) => {
        const dateA = this.isValidDate(a.project.dueDate)
          ? a.project.dueDate
          : '9999-12-31';

        const dateB = this.isValidDate(b.project.dueDate)
          ? b.project.dueDate
          : '9999-12-31';

        return dateA.localeCompare(dateB);
      });
  }

  get recentlyStartedProjects(): Project[] {
    return [...this.projects()]
      .filter(project => this.isValidDate(project.startDate))
      .sort((a, b) => b.startDate.localeCompare(a.startDate))
      .slice(0, 5);
  }

  getProjectProgress(projectId: string): number {
    const tasks = this.topLevelTasks.filter(
      item => item.project.id === projectId,
    );

    const included = tasks.filter(item =>
      ['todo', 'inprogress', 'done'].includes(item.category),
    );

    if (included.length === 0) return 0;

    const completed = included.filter(
      item => item.category === 'done',
    ).length;

    return Math.round((completed / included.length) * 100);
  }

  formatDate(value: string): string {
    if (!this.isValidDate(value)) return 'No date set';

    const [year, month, day] = value.split('-').map(Number);

    return new Intl.DateTimeFormat('en', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
    }).format(new Date(year, month - 1, day));
  }

  private isValidDate(value: string): boolean {
    return !!value && value !== '0001-01-01';
  }

  private localDateString(): string {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  private daysBetween(from: string, to: string): number {
    const [fromYear, fromMonth, fromDay] = from.split('-').map(Number);
    const [toYear, toMonth, toDay] = to.split('-').map(Number);

    const fromTime = Date.UTC(fromYear, fromMonth - 1, fromDay);
    const toTime = Date.UTC(toYear, toMonth - 1, toDay);

    return Math.max(
      1,
      Math.floor((toTime - fromTime) / 86_400_000),
    );
  }
}
