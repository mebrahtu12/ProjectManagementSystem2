import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface TeamMember { id: string; userId: string; fullName: string; email: string; role: string; projectRole: string; }
interface TeamPermission { id: string; resourceType: string; accessLevel: string; }
interface ProjectTeam { id: string; name: string; description: string; status: string; members: TeamMember[]; permissions: TeamPermission[]; }
interface ProjectMember { id: string; userId: string; fullName: string; email: string; role: string; }

@Component({
  selector: 'app-project-teams',
  templateUrl: './project-teams.html',
  styleUrl: './project-teams.css',
})
export class ProjectTeams implements OnInit {
  private readonly http = inject(HttpClient);
  readonly organizationId = input.required<string>();
  readonly projectId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly canManage = input(false);

  readonly teams = signal<ProjectTeam[]>([]);
  readonly projectMembers = signal<ProjectMember[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  readonly areas = ['Tasks', 'Planning', 'Sprints', 'Retrospectives', 'Members'];

  private get baseUrl(): string {
    return `/api/organizations/${this.organizationId()}/projects/${this.projectId()}`;
  }
  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  ngOnInit(): void { void this.load(); }

  async load(): Promise<void> {
    this.loading.set(true);
    try {
      const [teams, members] = await Promise.all([
        firstValueFrom(this.http.get<ProjectTeam[]>(`${this.baseUrl}/teams`, this.options)),
        firstValueFrom(this.http.get<ProjectMember[]>(`${this.baseUrl}/members`, this.options)),
      ]);
      this.teams.set(teams.filter((team) => team.status === 'Active'));
      this.projectMembers.set(members.filter((member) => member.role !== 'ProjectManager'));
    } catch (error) {
      this.error.set(this.message(error, 'Could not load project teams.'));
    } finally { this.loading.set(false); }
  }

  permissionFor(team: ProjectTeam, area: string): string {
    return team.permissions.find((item) => item.resourceType === area)?.accessLevel ?? 'Write';
  }

  async createTeam(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    const data = new FormData(form);
    await this.run('Team created.', async () => {
      await firstValueFrom(this.http.post(`${this.baseUrl}/teams`, {
        name: String(data.get('name') ?? ''),
        description: String(data.get('description') ?? ''),
      }, this.options));
      form.reset();
    });
  }

  async addMember(event: Event, team: ProjectTeam, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    const data = new FormData(form);
    await this.run('Member added to team.', async () => {
      await firstValueFrom(this.http.post(`${this.baseUrl}/teams/${team.id}/members`, {
        userId: String(data.get('userId') ?? ''),
        role: String(data.get('role') ?? 'Member'),
      }, this.options));
    });
  }

  async removeMember(team: ProjectTeam, member: TeamMember): Promise<void> {
    await this.run('Member removed from team.', async () => {
      await firstValueFrom(this.http.delete(`${this.baseUrl}/teams/${team.id}/members/${member.id}`, this.options));
    });
  }

  async setPermission(team: ProjectTeam, area: string, select: HTMLSelectElement): Promise<void> {
    await this.run(`${area} permission saved.`, async () => {
      await firstValueFrom(this.http.put(`${this.baseUrl}/teams/${team.id}/permissions`, {
        resourceType: area,
        accessLevel: select.value,
      }, this.options));
    });
  }

  async deleteTeam(team: ProjectTeam): Promise<void> {
    await this.run('Team removed.', async () => {
      await firstValueFrom(this.http.delete(`${this.baseUrl}/teams/${team.id}`, this.options));
    });
  }

  private async run(success: string, action: () => Promise<void>): Promise<void> {
    this.saving.set(true); this.error.set(''); this.notice.set('');
    try { await action(); this.notice.set(success); await this.load(); }
    catch (error) { this.error.set(this.message(error, 'Something went wrong.')); }
    finally { this.saving.set(false); }
  }

  private message(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      const body = error.error as { message?: string } | string | null;
      if (typeof body === 'string' && body) return body;
      if (body && typeof body === 'object' && body.message) return body.message;
    }
    return fallback;
  }
}
