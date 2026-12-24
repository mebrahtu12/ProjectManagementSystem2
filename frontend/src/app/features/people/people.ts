import { DatePipe } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

type MemberStatus = 'Active' | 'Inactive';
type OrgRole = 'Admin' | 'Member';
type TeamRole = 'Lead' | 'Member';

interface OrganizationMember {
  id: string;
  userId: string;
  fullName: string;
  email: string;
  status: MemberStatus;
  joinedAt: string;
  roleName: string;
}

interface Team {
  id: string;
  organizationId: string;
  name: string;
  status: MemberStatus;
  description: string;
  createdAt: string;
}

interface TeamMember {
  id: string;
  organizationId: string;
  teamId: string;
  userId: string;
  role: TeamRole;
  status: MemberStatus;
  joinedAt: string;
}

@Component({
  selector: 'app-people',
  templateUrl: './people.html',
  styleUrl: './people.css',
  imports: [DatePipe],
})
export class People implements OnInit {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly organizationRole = input<'Owner' | 'Admin' | 'Member'>('Member');
  readonly userId = input('');

  get canManagePeople(): boolean {
    return this.organizationRole() === 'Owner' || this.organizationRole() === 'Admin';
  }

  canManageMember(member: OrganizationMember): boolean {
    if (!this.canManagePeople) return false;
    if (member.roleName === 'Owner') return false;
    if (member.userId.toLowerCase() === this.userId().toLowerCase()) return false;
    // Admins manage Members only; only the Owner manages Admins.
    if (this.organizationRole() === 'Admin' && member.roleName === 'Admin') return false;
    return true;
  }

  readonly activeTab = signal<'members' | 'teams'>('members');
  readonly members = signal<OrganizationMember[]>([]);
  readonly teams = signal<Team[]>([]);
  readonly teamMembers = signal<TeamMember[]>([]);
  readonly selectedTeam = signal<Team | null>(null);

  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  readonly search = signal('');

  readonly showMemberForm = signal(false);
  readonly showTeamForm = signal(false);
  readonly showTeamMemberForm = signal(false);
  readonly editingTeam = signal<Team | null>(null);
  readonly editingMember = signal<OrganizationMember | null>(null);

  private get baseUrl(): string {
    return `/api/organizations/${this.organizationId()}`;
  }

  private get options() {
    return { headers: { Authorization: `Bearer ${this.accessToken()}` } };
  }

  get filteredMembers(): OrganizationMember[] {
    const term = this.search().trim().toLowerCase();
    if (!term) return this.members();
    return this.members().filter(member =>
      `${member.fullName} ${member.email}`.toLowerCase().includes(term),
    );
  }

  get activeMembersCount(): number {
    return this.members().filter(member => member.status === 'Active').length;
  }

  get activeTeamsCount(): number {
    return this.teams().filter(team => team.status === 'Active').length;
  }

  ngOnInit(): void {
    void this.loadAll();
  }

  async loadAll(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      const [members, teams] = await Promise.all([
        firstValueFrom(this.http.get<OrganizationMember[]>(`${this.baseUrl}/members`, this.options)),
        firstValueFrom(this.http.get<Team[]>(`${this.baseUrl}/teams`, this.options)),
      ]);
      this.members.set(members);
      this.teams.set(teams);
      if (this.selectedTeam()) {
        const refreshed = teams.find(team => team.id === this.selectedTeam()?.id) ?? null;
        this.selectedTeam.set(refreshed);
        if (refreshed) await this.loadTeamMembers(refreshed);
      }
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load organization people.'));
    } finally {
      this.loading.set(false);
    }
  }

  async loadTeamMembers(team: Team): Promise<void> {
    this.selectedTeam.set(team);
    this.error.set('');
    try {
      const result = await firstValueFrom(
        this.http.get<TeamMember[]>(
          `${this.baseUrl}/teams/${team.id}/members`,
          this.options,
        ),
      );
      this.teamMembers.set(result);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load team members.'));
    }
  }

  memberName(userId: string): string {
    return this.members().find(member => member.userId === userId)?.fullName ?? 'Organization member';
  }

  memberEmail(userId: string): string {
    return this.members().find(member => member.userId === userId)?.email ?? userId;
  }

  openMemberForm(member: OrganizationMember | null = null): void {
    this.editingMember.set(member);
    this.error.set('');
    this.notice.set('');
    this.showMemberForm.set(true);
  }

  closeMemberForm(): void {
    this.showMemberForm.set(false);
    this.editingMember.set(null);
  }

  async saveMember(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;
    const data = new FormData(form);
    const email = String(data.get('email') ?? '').trim();
    const roleName = String(data.get('roleName') ?? '') as OrgRole;
    const status = String(data.get('status') ?? '') as MemberStatus;
    const editing = this.editingMember();

    if (!editing && !email) {
      this.error.set('Enter the email address of an existing registered user.');
      return;
    }
    if (!editing && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      this.error.set('Enter a valid email address, for example name@company.com.');
      return;
    }
    if (!editing && !['Admin', 'Member'].includes(roleName)) {
      this.error.set('Choose an organization role.');
      return;
    }
    if (editing && !roleName && !status) {
      this.error.set('Choose a role or status to update.');
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      if (editing) {
        const body: { roleName?: OrgRole; status?: MemberStatus } = {};
        if (roleName) body.roleName = roleName;
        if (status) body.status = status;
        const updated = await firstValueFrom(
          this.http.put<OrganizationMember>(
            `${this.baseUrl}/members/${editing.id}`,
            body,
            this.options,
          ),
        );
        this.members.update(items => items.map(item => item.id === editing.id ? updated : item));
        this.notice.set(`${updated.fullName}'s membership was updated.`);
      } else {
        const created = await firstValueFrom(
          this.http.post<OrganizationMember>(
            `${this.baseUrl}/members`,
            { email, roleName },
            this.options,
          ),
        );
        this.members.update(items => [...items, created]);
        this.notice.set(`${created.fullName} was added to the organization.`);
      }
      this.closeMemberForm();
    } catch (error) {
      this.error.set(this.requestError(error, editing ? 'Could not update membership.' : 'Could not add member.'));
    } finally {
      this.saving.set(false);
    }
  }

  async removeMember(member: OrganizationMember): Promise<void> {
    if (!window.confirm(`Remove ${member.fullName} from this organization?`)) return;
    this.error.set('');
    try {
      await firstValueFrom(
        this.http.delete(`${this.baseUrl}/members/${member.id}`, this.options),
      );
      this.members.update(items => items.filter(item => item.id !== member.id));
      this.notice.set(`${member.fullName} was removed from the organization.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not remove this member.'));
    }
  }

  openTeamForm(team: Team | null = null): void {
    this.editingTeam.set(team);
    this.error.set('');
    this.notice.set('');
    this.showTeamForm.set(true);
  }

  closeTeamForm(): void {
    this.showTeamForm.set(false);
    this.editingTeam.set(null);
  }

  async saveTeam(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;
    const data = new FormData(form);
    const body = {
      name: String(data.get('name') ?? '').trim(),
      description: String(data.get('description') ?? '').trim(),
    };
    if (body.name.length < 2) {
      this.error.set('Team name must contain at least two characters.');
      return;
    }

    const editing = this.editingTeam();
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      if (editing) {
        const updated = await firstValueFrom(
          this.http.put<Team>(`${this.baseUrl}/teams/${editing.id}`, body, this.options),
        );
        this.teams.update(items => items.map(item => item.id === updated.id ? updated : item));
        if (this.selectedTeam()?.id === updated.id) this.selectedTeam.set(updated);
        this.notice.set(`${updated.name} was updated.`);
      } else {
        const created = await firstValueFrom(
          this.http.post<Team>(`${this.baseUrl}/teams`, body, this.options),
        );
        this.teams.update(items => [created, ...items]);
        this.notice.set(`${created.name} was created.`);
      }
      this.closeTeamForm();
    } catch (error) {
      this.error.set(this.requestError(error, editing ? 'Could not update team.' : 'Could not create team.'));
    } finally {
      this.saving.set(false);
    }
  }

  async changeTeamStatus(team: Team): Promise<void> {
    const action = team.status === 'Active' ? 'deactivate' : 'reactivate';
    if (action === 'deactivate' && !window.confirm(`Deactivate ${team.name}?`)) return;
    this.error.set('');
    try {
      if (action === 'deactivate') {
        await firstValueFrom(this.http.delete(`${this.baseUrl}/teams/${team.id}`, this.options));
      } else {
        await firstValueFrom(this.http.patch(`${this.baseUrl}/teams/${team.id}/reactivate`, {}, this.options));
      }
      const updated = { ...team, status: action === 'deactivate' ? 'Inactive' : 'Active' } as Team;
      this.teams.update(items => items.map(item => item.id === team.id ? updated : item));
      if (this.selectedTeam()?.id === team.id) this.selectedTeam.set(updated);
      this.notice.set(`${team.name} was ${action === 'deactivate' ? 'deactivated' : 'reactivated'}.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not change team status.'));
    }
  }

  openTeamMemberForm(): void {
    this.error.set('');
    this.showTeamMemberForm.set(true);
  }

  async addTeamMember(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    const team = this.selectedTeam();
    if (!team || this.saving()) return;
    const data = new FormData(form);
    const email = String(data.get('email') ?? '').trim().toLowerCase();
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
      this.error.set('Enter a valid email address for the team member.');
      return;
    }
    const role = String(data.get('role') ?? 'Member') as TeamRole;
    this.saving.set(true);
    this.error.set('');
    try {
      await firstValueFrom(
        this.http.post(
          `${this.baseUrl}/teams/${team.id}/members`,
          { email, role },
          this.options,
        ),
      );
      await this.loadTeamMembers(team);
      this.showTeamMemberForm.set(false);
      this.notice.set('Team membership was saved.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not add this team member.'));
    } finally {
      this.saving.set(false);
    }
  }

  async updateTeamMember(member: TeamMember, changes: { role?: TeamRole; status?: MemberStatus }): Promise<void> {
    const team = this.selectedTeam();
    if (!team) return;
    try {
      await firstValueFrom(
        this.http.put(
          `${this.baseUrl}/teams/${team.id}/members/${member.id}`,
          changes,
          this.options,
        ),
      );
      await this.loadTeamMembers(team);
      this.notice.set('Team member updated.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not update team member.'));
    }
  }

  async removeTeamMember(member: TeamMember): Promise<void> {
    const team = this.selectedTeam();
    if (!team || !window.confirm(`Remove ${this.memberName(member.userId)} from this team?`)) return;
    try {
      await firstValueFrom(
        this.http.delete(`${this.baseUrl}/teams/${team.id}/members/${member.id}`, this.options),
      );
      await this.loadTeamMembers(team);
      this.notice.set('Team member deactivated.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not remove team member.'));
    }
  }

  private requestError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 401) return 'Your session has expired. Sign in again to continue.';
      if (error.status === 403) return 'You do not have permission to perform this action.';
      if (error.status === 404 && typeof error.error?.message === 'string') return error.error.message;
      if (error.status === 409 && typeof error.error?.message === 'string') return error.error.message;
      if (typeof error.error?.message === 'string') return error.error.message;
      if (error.status) return `${fallback} (HTTP ${error.status})`;
    }
    return fallback;
  }
}
