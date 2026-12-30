
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Component, inject, input, output, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { Projects } from '../projects/projects';
import type { ProjectWorkspaceTab } from '../projects/projects';
import { People } from '../people/people';
import { ProjectAccess } from '../project-access/project-access';
import { OrganizationSettings } from '../organization-settings/organization-settings';
import type { SettingsTab } from '../organization-settings/organization-settings';
import { OrganizationAdmin } from '../organization-admin/organization-admin';
import type { AdminTab } from '../organization-admin/organization-admin';
import { OwnerOverview } from '../owner-overview/owner-overview';
import { Notifications } from '../notifications/notifications';

interface Organization {
  id: string;
  name: string;
  slug: string;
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

type WorkspaceSection =
  | 'overview'
  | 'projects'
  | 'people'
  | 'access'
  | 'administration'
  | 'settings'
  | 'notifications';

@Component({
  selector: 'app-organizations',
  templateUrl: './organizations.html',
  styleUrl: './organizations.css',
  imports: [
    Projects,
    People,
    ProjectAccess,
    OrganizationSettings,
    OrganizationAdmin,
    OwnerOverview,
    Notifications,
  ],
})
export class Organizations {
  private readonly http = inject(HttpClient);

  readonly accessToken = input.required<string>();
readonly userId = input.required<string>();
readonly userFullName = input.required<string>();
  readonly profileChanged = output<string>();
  readonly sessionRevoked = output<void>();

  readonly organization = signal<Organization | null>(null);
  readonly currentUserRole = signal<'Owner' | 'Admin' | 'Member' | null>(null);

  readonly roleLoading = signal(false);
  readonly roleError = signal('');
  readonly activeSection = signal<WorkspaceSection>('overview');

  // Project sub-navigation in the sidebar: set when a project is opened.
  readonly openedProjectName = signal<string | null>(null);
  readonly projectTab = signal<ProjectWorkspaceTab>('tasks');

  onProjectOpened(name: string | null): void {
    this.openedProjectName.set(name);
    if (name) this.projectTab.set('tasks');
  }

  selectProjectTab(tab: ProjectWorkspaceTab): void {
    this.projectTab.set(tab);
    this.activeSection.set('projects');
  }

  // Administration sub-navigation in the sidebar.
  readonly adminTab = signal<AdminTab>('api-keys');

  selectAdminTab(tab: AdminTab): void {
    this.adminTab.set(tab);
    this.activeSection.set('administration');
  }

  // Settings sub-navigation in the sidebar, grouped Personal/Workspace/General.
  readonly settingsTab = signal<SettingsTab>('profile');

  selectSettingsTab(tab: SettingsTab): void {
    this.settingsTab.set(tab);
    this.activeSection.set('settings');
  }

  onOrganizationChanged(updated: Organization): void {
    this.organization.set({ id: updated.id, name: updated.name, slug: updated.slug });
  }

  onWorkspaceLeft(): void {
    this.switchOrganization();
  }

  readonly mode = signal<'create' | 'open'>('create');
  readonly busy = signal(false);
  readonly error = signal('');

  get currentUserRoleLabel(): string {
    const role = this.currentUserRole();

    if (role === 'Owner') return 'Owner';
    if (role === 'Admin') return 'Organization Admin';
    if (role === 'Member') return 'Member';

    return 'Unknown';
  }

  get canManageOrganization(): boolean {
    return this.currentUserRole() === 'Owner' ||
      this.currentUserRole() === 'Admin';
  }

  get activeSectionTitle(): string {
    switch (this.activeSection()) {
      case 'overview':
        return 'Owner overview';
      case 'projects':
        return 'Projects';
      case 'people':
        return 'People';
      case 'access':
        return 'Access control';
      case 'administration':
        return 'Administration';
      case 'settings':
        return 'Settings';
      case 'notifications':
        return 'Notifications';
      default:
        return 'Projects';
    }
  }

  get activeSectionSubtitle(): string {
    switch (this.activeSection()) {
      case 'overview':
        return 'Organization summary, project health, and people at a glance.';
      case 'projects':
        return 'Create projects, then open one project to manage its work.';
      case 'people':
        return 'Manage organization members, admins, and teams.';
      case 'access':
        return 'Control who can access each project.';
      case 'administration':
        return 'API keys, SSO connections, and audit logs.';
      case 'settings':
        return 'Personal, workspace, and general settings for your role.';
      case 'notifications':
        return 'Approval requests, sent-back tasks, and confirmations.';
      default:
        return '';
    }
  }

  changeMode(mode: 'create' | 'open'): void {
    this.mode.set(mode);
    this.error.set('');
  }

  selectSection(section: WorkspaceSection): void {
    const role = this.currentUserRole();

    if (section !== 'projects') {
      this.openedProjectName.set(null);
    }

    // Owner-only overview.
    if (section === 'overview' && role !== 'Owner') {
      this.activeSection.set('projects');
      return;
    }

    // Organization management sections are not shown to regular members.
    if (
      (section === 'access' ||
        section === 'administration') &&
      role !== 'Owner' &&
      role !== 'Admin'
    ) {
      this.activeSection.set('projects');
      return;
    }

    this.activeSection.set(section);
  }

  switchOrganization(): void {
    this.organization.set(null);
    this.currentUserRole.set(null);
    this.roleError.set('');
    this.roleLoading.set(false);
    this.activeSection.set('overview');
    this.changeMode('open');
  }

  async loadCurrentUserRole(organizationId: string): Promise<void> {
    this.currentUserRole.set(null);
    this.roleError.set('');
    this.roleLoading.set(true);

    const headers = new HttpHeaders({
      Authorization: `Bearer ${this.accessToken()}`,
    });

    try {
      const members = await firstValueFrom(
        this.http.get<OrganizationMember[]>(
          `/api/organizations/${organizationId}/members`,
          { headers },
        ),
      );

      const currentMember = members.find(
        member =>
          member.userId.toLowerCase() === this.userId().toLowerCase(),
      );

      if (!currentMember) {
        this.roleError.set('Your membership could not be found.');
        return;
      }

      const role = currentMember.roleName;

      if (role === 'Owner' || role === 'Admin' || role === 'Member') {
        this.currentUserRole.set(role);
        this.activeSection.set(role === 'Owner' ? 'overview' : 'projects');
        try {
          const prefs = await firstValueFrom(
            this.http.get<{ defaultLandingPage: string }>('/api/settings/preferences', { headers }),
          );
          const landing = prefs.defaultLandingPage?.toLowerCase() as WorkspaceSection;
          if (['overview', 'projects', 'people', 'notifications', 'settings'].includes(landing))
            this.selectSection(landing);
        } catch { /* Preferences apply after the Settings migration; default landing stays. */ }
      } else {
        this.roleError.set('Your organization role is not recognized.');
      }
    } catch (error) {
      this.roleError.set(
        error instanceof HttpErrorResponse && error.status === 403
          ? 'You do not have permission to view organization members.'
          : 'Could not determine your organization role.',
      );
    } finally {
      this.roleLoading.set(false);
    }
  }

  async submit(event: Event, name: string, slug: string): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;

    this.error.set('');

    const creating = this.mode() === 'create';
    const organizationName = name.trim();
    const organizationSlug = slug.trim().toLowerCase();

    if (!/^[a-z0-9-]{2,50}$/.test(organizationSlug)) {
      this.error.set(
        'Use 2–50 lowercase letters, numbers, or hyphens for the slug.',
      );
      return;
    }

    if (creating && organizationName.length < 2) {
      this.error.set(
        'Enter an organization name with at least two characters.',
      );
      return;
    }

    const url = '/api/organizations';
    const headers = new HttpHeaders({
      Authorization: `Bearer ${this.accessToken()}`,
    });

    this.busy.set(true);

    try {
      if (creating) {
        const created = await firstValueFrom(
          this.http.post<Organization>(
            url,
            {
              name: organizationName,
              slug: organizationSlug,
              plan: 'Free',
              status: 'Active',
            },
            { headers },
          ),
        );

        this.organization.set(created);
        await this.loadCurrentUserRole(created.id);
      } else {
        const found = await firstValueFrom(
          this.http.get<Organization>(
            `${url}/slug/${encodeURIComponent(organizationSlug)}`,
            { headers },
          ),
        );

        const accessible = await firstValueFrom(
          this.http.get<Organization>(`${url}/${found.id}`, { headers }),
        );

        this.organization.set(accessible);
        await this.loadCurrentUserRole(accessible.id);
      }
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;

      switch (status) {
        case 401:
          this.error.set('Please sign out and sign in again.');
          break;
        case 403:
          this.error.set(
            'Your account does not have access to this organization, or the organization is deactivated (only its Owner can open it and reactivate it from Settings → Danger zone).',
          );
          break;
        case 404:
          this.error.set('No organization was found with that slug.');
          break;
        case 409:
          this.error.set('That slug is already in use. Choose another.');
          break;
        default:
          this.error.set(
            'The organization request failed. Check the form and try again.',
          );
      }
    } finally {
      this.busy.set(false);
    }
  }
}
