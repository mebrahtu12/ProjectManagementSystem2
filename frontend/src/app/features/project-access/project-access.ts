
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DatePipe } from '@angular/common';

interface Project {
  id: string;
  name: string;
  key: string;
  status: string;
}

interface ProjectMember {
  id: string;
  userId: string;
  fullName: string;
  email: string;
  role: string;
  joinedAt: string;
}

interface OrganizationMember {
  id: string;
  userId: string;
  fullName: string;
  email: string;
  status: string;
}

interface Team {
  id: string;
  name: string;
  status: string;
}

interface ResourcePermission {
  id: string;
  resourceType: string;
  resourceId: string;
  accessLevel: string;
  userId: string;
  teamId: string;
}

@Component({
  selector: 'app-project-access',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './project-access.html',
  styleUrl: './project-access.css',
})
export class ProjectAccess implements OnInit {
  private readonly http = inject(HttpClient);

 readonly organizationId = input.required<string>();
readonly accessToken = input.required<string>();


  readonly projects = signal<Project[]>([]);
  readonly members = signal<ProjectMember[]>([]);
  readonly organizationMembers = signal<OrganizationMember[]>([]);
  readonly teams = signal<Team[]>([]);
  readonly permissions = signal<ResourcePermission[]>([]);

  readonly selectedProjectId = signal('');
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly notice = signal('');

  readonly activeTab = signal<'members' | 'permissions'>('members');
  readonly showAddMember = signal(false);
  readonly showAddPermission = signal(false);

  private get baseUrl(): string {
    return `/api/organizations/${this.organizationId()}`;
  }

  private get options() {
    return {
      headers: {
        Authorization: `Bearer ${this.accessToken()}`,
      },
    };
  }

  async ngOnInit(): Promise<void> {
    await this.loadInitial();
  }

  async loadInitial(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      const results = await Promise.allSettled([
        firstValueFrom(
          this.http.get<Project[]>(
            `${this.baseUrl}/projects`,
            this.options,
          ),
        ),
        firstValueFrom(
          this.http.get<OrganizationMember[]>(
            `${this.baseUrl}/members`,
            this.options,
          ),
        ),
        firstValueFrom(
          this.http.get<Team[]>(
            `${this.baseUrl}/teams`,
            this.options,
          ),
        ),
        firstValueFrom(
          this.http.get<ResourcePermission[]>(
            `${this.baseUrl}/resource-permissions`,
            this.options,
          ),
        ),
      ]);

      const [projects, orgMembers, teams, permissions] = results;

      if (projects.status === 'fulfilled') {
        this.projects.set(projects.value);

        if (!this.selectedProjectId() && projects.value.length) {
          this.selectedProjectId.set(projects.value[0].id);
        }
      }

      if (orgMembers.status === 'fulfilled') {
        this.organizationMembers.set(
          orgMembers.value.filter((member) => member.status === 'Active'),
        );
      }

      if (teams.status === 'fulfilled') {
        this.teams.set(
          teams.value.filter((team) => team.status === 'Active'),
        );
      }

      if (permissions.status === 'fulfilled') {
        this.permissions.set(permissions.value);
      }

      const failedRequests = results
        .map((result, index) => ({
          result,
          name: [
            'Projects',
            'Organization members',
            'Teams',
            'Resource permissions',
          ][index],
        }))
        .filter((item) => item.result.status === 'rejected');

      if (failedRequests.length > 0) {
        this.error.set(
          `Could not load: ${failedRequests
            .map((item) => item.name)
            .join(', ')}.`,
        );
      }

      if (this.selectedProjectId()) {
        await this.loadProjectMembers();
      } else {
        this.members.set([]);
      }
    } catch (e) {
      this.setError(e, 'Could not load project access data.');
    } finally {
      this.loading.set(false);
    }
  }

  async selectProject(projectId: string): Promise<void> {
    this.selectedProjectId.set(projectId);
    this.showAddMember.set(false);
    await this.loadProjectMembers();
  }

  async loadProjectMembers(): Promise<void> {
    const projectId = this.selectedProjectId();

    if (!projectId) {
      this.members.set([]);
      return;
    }

    try {
      const result = await firstValueFrom(
        this.http.get<ProjectMember[]>(
          `${this.baseUrl}/projects/${projectId}/members`,
          this.options,
        ),
      );

      this.members.set(result);
    } catch (e) {
      this.setError(e, 'Could not load members for this project.');
    }
  }

  async addProjectMember(
    event: Event,
    form: HTMLFormElement,
  ): Promise<void> {
    event.preventDefault();

    if (this.saving()) return;

    const data = new FormData(form);
    const email = String(data.get('email') ?? '').trim();
    const role = String(data.get('role') ?? 'Member');

    if (!email || !this.selectedProjectId()) return;

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await firstValueFrom(
        this.http.post(
          `${this.baseUrl}/projects/${this.selectedProjectId()}/members`,
          { email, role },
          this.options,
        ),
      );

      form.reset();
      this.showAddMember.set(false);

      await this.loadProjectMembers();

      this.notice.set('Project member added successfully.');
    } catch (e) {
      this.setError(
        e,
        'Could not add this member. The user must already belong to the organization.',
      );
    } finally {
      this.saving.set(false);
    }
  }

  async updateMemberRole(
    member: ProjectMember,
    role: string,
  ): Promise<void> {
    const normalizedRole = this.normalizeProjectRole(role);
    const currentRole = this.normalizeProjectRole(member.role);

    if (!normalizedRole || normalizedRole === currentRole) return;

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await firstValueFrom(
        this.http.put(
          `${this.baseUrl}/projects/${this.selectedProjectId()}/members/${member.id}`,
          { role: normalizedRole },
          this.options,
        ),
      );

      await this.loadProjectMembers();

      this.notice.set('Project role updated.');
    } catch (e) {
      this.setError(e, 'Could not update the project role.');
    } finally {
      this.saving.set(false);
    }
  }

  async removeMember(member: ProjectMember): Promise<void> {
    if (!confirm(`Remove ${member.fullName} from this project?`)) {
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await firstValueFrom(
        this.http.delete(
          `${this.baseUrl}/projects/${this.selectedProjectId()}/members/${member.id}`,
          this.options,
        ),
      );

      await this.loadProjectMembers();

      this.notice.set('Project member removed.');
    } catch (e) {
      this.setError(
        e,
        'Could not remove this member. Project owners cannot be removed.',
      );
    } finally {
      this.saving.set(false);
    }
  }

  async addPermission(
    event: Event,
    form: HTMLFormElement,
  ): Promise<void> {
    event.preventDefault();

    if (this.saving()) return;

    const data = new FormData(form);

    const body = {
      resourceType: String(data.get('resourceType') ?? ''),
      resourceId: String(data.get('resourceId') ?? '').trim(),
      accessLevel: String(data.get('accessLevel') ?? 'Read'),
      userId: String(data.get('userId') ?? ''),
      teamId: String(data.get('teamId') ?? ''),
    };

    if (!body.resourceId || !body.userId || !body.teamId) {
      this.error.set('Complete all permission fields.');
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await firstValueFrom(
        this.http.post(
          `${this.baseUrl}/resource-permissions`,
          body,
          this.options,
        ),
      );

      form.reset();
      this.showAddPermission.set(false);

      await this.loadPermissions();

      this.notice.set('Resource permission created.');
    } catch (e) {
      this.setError(
        e,
        'Could not create this permission. Check the resource ID and access rights.',
      );
    } finally {
      this.saving.set(false);
    }
  }

  async updatePermission(
    permission: ResourcePermission,
    accessLevel: string,
  ): Promise<void> {
    if (!accessLevel || accessLevel === permission.accessLevel) {
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await firstValueFrom(
        this.http.put(
          `${this.baseUrl}/resource-permissions/${permission.id}`,
          { accessLevel },
          this.options,
        ),
      );

      await this.loadPermissions();

      this.notice.set('Permission level updated.');
    } catch (e) {
      this.setError(e, 'Could not update this permission.');
    } finally {
      this.saving.set(false);
    }
  }

  async deletePermission(
    permission: ResourcePermission,
  ): Promise<void> {
    if (!confirm('Delete this resource permission?')) {
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');

    try {
      await firstValueFrom(
        this.http.delete(
          `${this.baseUrl}/resource-permissions/${permission.id}`,
          this.options,
        ),
      );

      await this.loadPermissions();

      this.notice.set('Permission deleted.');
    } catch (e) {
      this.setError(e, 'Could not delete this permission.');
    } finally {
      this.saving.set(false);
    }
  }

  async loadPermissions(): Promise<void> {
    const result = await firstValueFrom(
      this.http.get<ResourcePermission[]>(
        `${this.baseUrl}/resource-permissions`,
        this.options,
      ),
    );

    this.permissions.set(result);
  }

  memberName(userId: string): string {
    return (
      this.organizationMembers().find(
        (member) => member.userId === userId,
      )?.fullName ?? 'Team access'
    );
  }

  teamName(teamId: string): string {
    return (
      this.teams().find((team) => team.id === teamId)?.name ?? 'Team'
    );
  }

  normalizeProjectRole(role: string): string {
    const normalized = role.trim().toLowerCase();

    switch (normalized) {
      case 'manager':
      case 'projectmanager':
        return 'ProjectManager';

      case 'lead':
      case 'teamlead':
        return 'TeamLead';

      case 'viewer':
      case 'member':
        return 'Member';

      default:
        return role;
    }
  }

  private setError(error: unknown, fallback: string): void {
    const status =
      error instanceof HttpErrorResponse ? error.status : 0;

    if (status === 401) {
      this.error.set('Your session has expired. Sign in again.');
    } else if (status === 403) {
      this.error.set(
        'You do not have permission to perform this action.',
      );
    } else if (status === 404) {
      this.error.set(
        'The requested project, member, or resource was not found.',
      );
    } else if (status === 409) {
      const detail =
        error instanceof HttpErrorResponse
          ? error.error?.detail
          : null;

      this.error.set(
        typeof detail === 'string'
          ? detail
          : 'This operation conflicts with the current project state.',
      );
    } else {
      this.error.set(fallback);
    }
  }
}
