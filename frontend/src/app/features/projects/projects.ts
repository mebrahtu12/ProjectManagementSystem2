
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { ProjectMembers } from '../project-members/project-members';
import { ProjectTeams } from '../project-teams/project-teams';
import { Tasks } from '../tasks/tasks';
import { Phases } from '../phases/phases';
import { Milestones } from '../milestones/milestones';
import { Sprints } from '../sprints/sprints';
import { Goals } from '../goals/goals';
import { Baselines } from '../baselines/baselines';
import { Retrospectives } from '../retrospectives/retrospectives';

interface ProjectFields {
  name: string;
  key: string;
  startDate: string;
  dueDate: string;
  endDate: string;
}

interface Project extends ProjectFields {
  id: string;
  status: string;
}

type ProjectWorkspaceRole =
  | 'OrganizationAdmin'
  | 'ProjectManager'
  | 'TeamLead'
  | 'Member';

export type ProjectWorkspaceTab =
  | 'tasks'
  | 'phases'
  | 'milestones'
  | 'goals'
  | 'sprints'
  | 'retrospectives'
  | 'baselines'
  | 'members'
  | 'teams';

interface ProjectMemberRoleResponse {
  id: string;
  userId: string;
  role: string;
}

@Component({
  selector: 'app-projects',
  templateUrl: './projects.html',
  styleUrl: './projects.css',
  imports: [
    Tasks,
    Phases,
    Milestones,
    Sprints,
    Goals,
    Retrospectives,
    Baselines,
    ProjectMembers,
    ProjectTeams,
  ],
})
export class Projects implements OnInit {
  private readonly http = inject(HttpClient);

  readonly selectedProject = signal<Project | null>(null);

  // The sidebar sub-navigation (in Organizations) chooses which single
  // project functionality is displayed.
  readonly workspaceTab = input<ProjectWorkspaceTab>('tasks');
  readonly projectOpened = output<string | null>();

  readonly organizationId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly userId = input.required<string>();
  readonly organizationRole = input.required<'Owner' | 'Admin' | 'Member'>();

  // Only Owner/Admin create or manage projects. ProjectManager,
  // TeamLead, and Member work inside assigned projects only.
  get canManageProjects(): boolean {
    return this.organizationRole() === 'Owner' || this.organizationRole() === 'Admin';
  }

  // Planning (phases/milestones/goals/sprints/baselines/members):
  // Owner/Admin/ProjectManager. Tasks and assignment also TeamLead.
  // Member only updates assigned-task status.
  get canManagePlanning(): boolean {
    return (
      this.projectRole() === 'OrganizationAdmin' ||
      this.projectRole() === 'ProjectManager'
    );
  }

  get canManageTasks(): boolean {
    return this.canManagePlanning || this.projectRole() === 'TeamLead';
  }

  readonly projects = signal<Project[]>([]);
  readonly loading = signal(true);
  readonly loadFailed = signal(false);
  readonly saving = signal(false);
  readonly showForm = signal(false);
  readonly editingProject = signal<Project | null>(null);
  readonly error = signal('');
  readonly notice = signal('');

  // Current user's access to the selected project.
  readonly projectRole = signal<ProjectWorkspaceRole | null>(null);
  readonly projectRoleLoading = signal(false);
  readonly projectRoleError = signal('');

  private projectRoleRequestId = 0;

  private get url(): string {
    return `/api/organizations/${this.organizationId()}/projects`;
  }

  private get options() {
    return {
      headers: {
        Authorization: `Bearer ${this.accessToken()}`,
      },
    };
  }

  ngOnInit(): void {
    void this.loadProjects();
  }

  async loadProjects(): Promise<void> {
    this.loading.set(true);
    this.loadFailed.set(false);
    this.error.set('');

    try {
      const projects = await firstValueFrom(
        this.http.get<Project[]>(this.url, this.options),
      );

      this.projects.set(projects);
    } catch (error) {
      this.loadFailed.set(true);
      this.error.set(
        this.requestError(error, 'Could not load projects.'),
      );
    } finally {
      this.loading.set(false);
    }
  }

  // Open a project and determine the current user's access.
  async openProject(project: Project): Promise<void> {
    const requestId = ++this.projectRoleRequestId;

    this.selectedProject.set(project);
    this.projectOpened.emit(project.name);
    this.projectRole.set(null);
    this.projectRoleError.set('');

    // Organization Owners and Admins have organization-level access.
    if (
      this.organizationRole() === 'Owner' ||
      this.organizationRole() === 'Admin'
    ) {
      this.projectRole.set('OrganizationAdmin');
      this.projectRoleLoading.set(false);
      return;
    }

    this.projectRoleLoading.set(true);

    try {
      const members = await firstValueFrom(
        this.http.get<ProjectMemberRoleResponse[]>(
          `${this.url}/${project.id}/members`,
          this.options,
        ),
      );

      // Ignore an outdated response if another project was opened.
      if (requestId !== this.projectRoleRequestId) return;

      const currentMember = members.find(
        member =>
          member.userId.toLowerCase() === this.userId().toLowerCase(),
      );

      if (!currentMember) {
        this.projectRoleError.set(
          'You are not a member of this project.',
        );
        return;
      }

      const normalizedRole = currentMember.role.trim().toLowerCase();

      switch (normalizedRole) {
        case 'manager':
        case 'projectmanager':
          this.projectRole.set('ProjectManager');
          break;

        case 'lead':
        case 'teamlead':
          this.projectRole.set('TeamLead');
          break;

        case 'member':
        case 'viewer':
          this.projectRole.set('Member');
          break;

        default:
          this.projectRoleError.set(
            `Unrecognized project role: ${currentMember.role}`,
          );
      }
    } catch (error) {
      if (requestId !== this.projectRoleRequestId) return;

      this.projectRoleError.set(
        this.requestError(
          error,
          'Could not determine your project role.',
        ),
      );
    } finally {
      if (requestId === this.projectRoleRequestId) {
        this.projectRoleLoading.set(false);
      }
    }
  }

  closeProject(): void {
    this.projectRoleRequestId++;

    this.selectedProject.set(null);
    this.projectOpened.emit(null);
    this.projectRole.set(null);
    this.projectRoleError.set('');
    this.projectRoleLoading.set(false);
  }

  async saveProject(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();

    if (this.saving()) return;

    this.error.set('');
    this.notice.set('');

    const editing = this.editingProject();
    const fields = new FormData(form);

    const project: ProjectFields = {
      name: String(fields.get('name') ?? '').trim(),
      key: String(fields.get('key') ?? '').trim().toUpperCase(),
      startDate: String(fields.get('startDate') ?? ''),
      dueDate: String(fields.get('dueDate') ?? ''),
      endDate: String(fields.get('endDate') ?? ''),
    };

    const status = String(fields.get('status') ?? '');

    if (
      project.name.length < 3 ||
      !/^[A-Z0-9_-]{2,20}$/.test(project.key)
    ) {
      this.error.set('Enter a project name and a valid project key.');
      return;
    }

    if (
      !project.startDate ||
      !project.dueDate ||
      !project.endDate ||
      project.dueDate < project.startDate ||
      project.endDate < project.startDate
    ) {
      this.error.set(
        'The due date and end date must be on or after the start date.',
      );
      return;
    }

    if (
      editing &&
      !['Active', 'OnHold', 'Completed'].includes(status)
    ) {
      this.error.set('Select a valid project status.');
      return;
    }

    this.saving.set(true);

    try {
      if (editing) {
        const updated = await firstValueFrom(
          this.http.put<Project>(
            `${this.url}/${editing.id}`,
            { ...project, status },
            this.options,
          ),
        );

        this.projects.update(projects =>
          projects.map(item =>
            item.id === updated.id ? updated : item,
          ),
        );

        if (this.selectedProject()?.id === updated.id) {
          this.selectedProject.set(updated);
        }

        this.notice.set(`${updated.name} was updated.`);
      } else {
        const created = await firstValueFrom(
          this.http.post<Project>(
            this.url,
            project,
            this.options,
          ),
        );

        this.projects.update(projects => [
          ...projects,
          created,
        ]);

        this.notice.set(`${created.name} was created.`);
      }

      this.closeProjectForm();
    } catch (error) {
      const message = editing
        ? 'Could not update the project.'
        : 'Could not create the project.';

      this.error.set(this.requestError(error, message));
    } finally {
      this.saving.set(false);
    }
  }

  openProjectForm(project: Project | null = null): void {
    this.editingProject.set(project);
    this.error.set('');
    this.notice.set('');
    this.showForm.set(true);
  }

  closeProjectForm(): void {
    this.showForm.set(false);
    this.editingProject.set(null);
    this.error.set('');
  }

  async archiveProject(project: Project): Promise<void> {
    if (
      this.loading() ||
      this.saving() ||
      this.showForm() ||
      project.status === 'Archived'
    ) {
      return;
    }

    if (!window.confirm(`Archive "${project.name}"?`)) return;

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      await firstValueFrom(
        this.http.delete<void>(
          `${this.url}/${project.id}`,
          this.options,
        ),
      );

      this.projects.update(items =>
        items.map(item =>
          item.id === project.id
            ? { ...item, status: 'Archived' }
            : item,
        ),
      );

      if (this.selectedProject()?.id === project.id) {
        this.closeProject();
      }

      this.notice.set(`${project.name} was archived.`);
    } catch (error) {
      this.error.set(
        this.requestError(error, 'Could not archive the project.'),
      );
    } finally {
      this.saving.set(false);
    }
  }

  async unarchiveProject(project: Project): Promise<void> {
    if (this.loading() || this.saving() || this.showForm() || project.status !== 'Archived') {
      return;
    }

    this.error.set('');
    this.notice.set('');
    this.saving.set(true);

    try {
      const restored = await firstValueFrom(
        this.http.post<Project>(`${this.url}/${project.id}/restore`, null, this.options),
      );

      this.projects.update((items) =>
        items.map((item) => (item.id === restored.id ? restored : item)),
      );
      this.notice.set(`${restored.name} was restored.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not restore the project.'));
    } finally {
      this.saving.set(false);
    }
  }

  private requestError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 401) {
        return 'Please sign out and sign in again.';
      }

      if (error.status === 403) {
        return 'Your account lacks permission for this action.';
      }

      if (error.status === 409) {
        return 'That project key is already in use.';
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
