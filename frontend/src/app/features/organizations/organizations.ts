import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Projects } from '../projects/projects';
import { People } from '../people/people';
import { ProjectAccess } from '../project-access/project-access';
import { OrganizationSettings } from '../organization-settings/organization-settings';
import { OrganizationAdmin } from '../organization-admin/organization-admin';

interface Organization {
  id: string;
  name: string;
  slug: string;
}

@Component({
  selector: 'app-organizations',
  templateUrl: './organizations.html',
  styleUrl: './organizations.css',
  imports: [Projects, People, ProjectAccess, OrganizationSettings, OrganizationAdmin],
})
export class Organizations {
  private readonly http = inject(HttpClient);

  readonly accessToken = input.required<string>();
  readonly organization = signal<Organization | null>(null);
  readonly mode = signal<'create' | 'open'>('create');
  readonly busy = signal(false);
  readonly error = signal('');
  readonly showOrganizationSettings = signal(false);

  changeMode(mode: 'create' | 'open'): void {
    this.mode.set(mode);
    this.error.set('');
  }
  openOrganizationSettings(): void {
    this.showOrganizationSettings.set(true);
  }

  closeOrganizationSettings(): void {
    this.showOrganizationSettings.set(false);
  }

  async submit(event: Event, name: string, slug: string): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;

    this.error.set('');
    const creating = this.mode() === 'create';
    const organizationName = name.trim();
    const organizationSlug = slug.trim().toLowerCase();

    if (!/^[a-z0-9-]{2,50}$/.test(organizationSlug)) {
      this.error.set('Use 2–50 lowercase letters, numbers, or hyphens for the slug.');
      return;
    }

    if (creating && organizationName.length < 2) {
      this.error.set('Enter an organization name with at least two characters.');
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
      } else {
        const found = await firstValueFrom(
          this.http.get<Organization>(`${url}/slug/${encodeURIComponent(organizationSlug)}`, {
            headers,
          }),
        );

        // The lookup gives us the ID. This endpoint checks organization access.
        const accessible = await firstValueFrom(
          this.http.get<Organization>(`${url}/${found.id}`, { headers }),
        );

        this.organization.set(accessible);
      }
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;

      switch (status) {
        case 401:
          this.error.set('Please sign out and sign in again.');
          break;
        case 403:
          this.error.set('Your account does not have access to this organization.');
          break;
        case 404:
          this.error.set('No organization was found with that slug.');
          break;
        case 409:
          this.error.set('That slug is already in use. Choose another.');
          break;
        default:
          this.error.set('The organization request failed. Check the form and try again.');
      }
    } finally {
      this.busy.set(false);
    }
  }
}
