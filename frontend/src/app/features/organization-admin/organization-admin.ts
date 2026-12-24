import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Component, effect, inject, input, signal, untracked } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DatePipe } from '@angular/common';

export type AdminTab = 'api-keys' | 'sso' | 'audit';

interface ApiKey {
  id: string;
  organizationId: string;
  name: string;
  scopes: string[];
  expiresAt: string;
  lastUsedAt: string | null;
  createdById: string;
}

interface CreatedApiKey {
  id: string;
  name: string;
  apiKey: string;
  expiresAt: string;
  scopes: string[];
}

interface SsoConnection {
  id: string;
  organizationId: string;
  protocol: 'OIDC' | 'SAML';
  domain: string;
  isActive: boolean;
  config: string;
}

interface AuditLog {
  id: string;
  organizationId: string;
  actorId: string;
  action: string;
  targetType: string;
  targetId: string;
  metadata: string;
  createdAt: string;
}

@Component({
  selector: 'app-organization-admin',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './organization-admin.html',
  styleUrl: './organization-admin.css',
})
export class OrganizationAdmin {
  private readonly http = inject(HttpClient);

  readonly organizationId = input.required<string>();
  readonly accessToken = input.required<string>();

  // Sidebar sub-navigation chooses which single functionality shows.
  readonly adminTab = input<AdminTab>('api-keys');

  constructor() {
    effect(() => {
      const tab = this.adminTab();
      untracked(() => this.selectTab(tab));
    });
  }

  readonly activeTab = signal<AdminTab>('api-keys');
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly notice = signal('');

  readonly apiKeys = signal<ApiKey[]>([]);
  readonly createdKey = signal<CreatedApiKey | null>(null);
  readonly confirmDeleteKeyId = signal<string | null>(null);

  readonly ssoConnections = signal<SsoConnection[]>([]);
  readonly editingSsoId = signal<string | null>(null);
  readonly confirmDeleteSsoId = signal<string | null>(null);
  readonly auditLogs = signal<AuditLog[]>([]);
  readonly auditAction = signal('');
  readonly auditTargetType = signal('');
  readonly auditActorId = signal('');
  readonly auditLimit = signal(100);

  private get organizationUrl(): string {
    return `/api/organizations/${this.organizationId()}`;
  }

  private get options() {
    return {
      headers: { Authorization: `Bearer ${this.accessToken()}` },
    };
  }

  selectTab(tab: AdminTab): void {
    this.activeTab.set(tab);
    this.error.set('');
    this.notice.set('');

    if (tab === 'api-keys') void this.loadApiKeys();
    if (tab === 'sso') void this.loadSsoConnections();
    if (tab === 'audit') void this.loadAuditLogs();
  }

  async loadApiKeys(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      const keys = await firstValueFrom(
        this.http.get<ApiKey[]>(`${this.organizationUrl}/api-keys`, this.options),
      );
      this.apiKeys.set(keys);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load API keys.'));
    } finally {
      this.loading.set(false);
    }
  }

  async createApiKey(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;

    const data = new FormData(form);
    const name = String(data.get('name') ?? '').trim();
    const scopes = String(data.get('scopes') ?? '')
      .split(',')
      .map((scope) => scope.trim())
      .filter(Boolean);
    const expiresInput = String(data.get('expiresAt') ?? '');

    if (name.length < 2 || scopes.length === 0 || !expiresInput) {
      this.error.set('Enter a name, at least one scope, and an expiration date.');
      return;
    }

    const expiresAt = new Date(expiresInput);
    if (Number.isNaN(expiresAt.getTime()) || expiresAt.getTime() <= Date.now()) {
      this.error.set('Choose an expiration date in the future.');
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    this.createdKey.set(null);

    try {
      const created = await firstValueFrom(
        this.http.post<CreatedApiKey>(
          `${this.organizationUrl}/api-keys`,
          { name, scopes, expiresAt: expiresAt.toISOString() },
          this.options,
        ),
      );
      this.createdKey.set(created);
      this.notice.set('API key created. Copy it now; the secret is shown only once.');
      form.reset();
      await this.loadApiKeys();
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not create the API key.'));
    } finally {
      this.saving.set(false);
    }
  }

  async revokeApiKey(keyId: string): Promise<void> {
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      await firstValueFrom(
        this.http.delete<void>(`${this.organizationUrl}/api-keys/${keyId}`, this.options),
      );
      this.apiKeys.update((keys) => keys.filter((key) => key.id !== keyId));
      this.confirmDeleteKeyId.set(null);
      this.notice.set('API key revoked.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not revoke the API key.'));
    } finally {
      this.saving.set(false);
    }
  }

  copyCreatedKey(): void {
    const value = this.createdKey()?.apiKey;
    if (!value) return;

    if (!navigator.clipboard?.writeText) {
      this.error.set('Clipboard access is unavailable. Select and copy the key manually.');
      return;
    }

    void navigator.clipboard
      .writeText(value)
      .then(() => this.notice.set('API key copied to clipboard.'))
      .catch(() => this.error.set('Could not copy the API key. Select and copy it manually.'));
  }

  async loadSsoConnections(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      const connections = await firstValueFrom(
        this.http.get<SsoConnection[]>(`${this.organizationUrl}/sso-connections`, this.options),
      );
      this.ssoConnections.set(connections);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load SSO connections.'));
    } finally {
      this.loading.set(false);
    }
  }

  async createSsoConnection(event: Event, form: HTMLFormElement): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;

    const data = new FormData(form);
    const protocol = String(data.get('protocol') ?? '');
    const domain = String(data.get('domain') ?? '')
      .trim()
      .toLowerCase();
    const config = String(data.get('config') ?? '').trim();

    if (!['OIDC', 'SAML'].includes(protocol) || !domain || !config) {
      this.error.set('Complete all SSO fields.');
      return;
    }

    try {
      const parsed = JSON.parse(config);
      if (!parsed || Array.isArray(parsed) || typeof parsed !== 'object') {
        this.error.set('SSO configuration must be a JSON object.');
        return;
      }
    } catch {
      this.error.set('Enter valid JSON for the SSO configuration.');
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      await firstValueFrom(
        this.http.post<SsoConnection>(
          `${this.organizationUrl}/sso-connections`,
          { protocol, domain, config },
          this.options,
        ),
      );
      form.reset();
      this.notice.set('SSO connection created.');
      await this.loadSsoConnections();
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not create the SSO connection.'));
    } finally {
      this.saving.set(false);
    }
  }

  async toggleSso(connection: SsoConnection): Promise<void> {
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      const updated = await firstValueFrom(
        this.http.patch<SsoConnection>(
          `${this.organizationUrl}/sso-connections/${connection.id}/status`,
          null,
          {
            ...this.options,
            params: { isActive: String(!connection.isActive) },
          },
        ),
      );
      this.ssoConnections.update((items) =>
        items.map((item) => (item.id === updated.id ? updated : item)),
      );
      this.notice.set(`SSO connection ${updated.isActive ? 'enabled' : 'disabled'}.`);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not update SSO status.'));
    } finally {
      this.saving.set(false);
    }
  }

  startEditSso(connection: SsoConnection): void {
    this.editingSsoId.set(connection.id);
    this.error.set('');
    this.notice.set('');
  }

  cancelEditSso(): void {
    this.editingSsoId.set(null);
  }

  async updateSsoConnection(
    event: Event,
    form: HTMLFormElement,
    connection: SsoConnection,
  ): Promise<void> {
    event.preventDefault();
    if (this.saving()) return;
    const data = new FormData(form);
    const protocol = String(data.get('protocol') ?? '');
    const domain = String(data.get('domain') ?? '')
      .trim()
      .toLowerCase();
    const config = String(data.get('config') ?? '').trim();
    if (!['OIDC', 'SAML'].includes(protocol) || !domain) {
      this.error.set('Choose a protocol and enter a valid domain.');
      return;
    }
    if (config) {
      try {
        const parsed = JSON.parse(config);
        if (!parsed || Array.isArray(parsed) || typeof parsed !== 'object') throw new Error();
      } catch {
        this.error.set('Replacement configuration must be a valid JSON object.');
        return;
      }
    }
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      await firstValueFrom(
        this.http.put<SsoConnection>(
          `${this.organizationUrl}/sso-connections/${connection.id}`,
          { protocol, domain, ...(config ? { config } : {}) },
          this.options,
        ),
      );
      this.editingSsoId.set(null);
      this.notice.set('SSO connection updated.');
      await this.loadSsoConnections();
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not update the SSO connection.'));
    } finally {
      this.saving.set(false);
    }
  }

  async deleteSsoConnection(connectionId: string): Promise<void> {
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      await firstValueFrom(
        this.http.delete<void>(
          `${this.organizationUrl}/sso-connections/${connectionId}`,
          this.options,
        ),
      );
      this.ssoConnections.update((items) => items.filter((item) => item.id !== connectionId));
      this.confirmDeleteSsoId.set(null);
      this.notice.set('SSO connection deleted.');
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not delete the SSO connection.'));
    } finally {
      this.saving.set(false);
    }
  }

  async loadAuditLogs(): Promise<void> {
    this.loading.set(true);
    this.error.set('');
    try {
      let params = new HttpParams().set('limit', String(this.auditLimit()));
      if (this.auditAction().trim()) params = params.set('action', this.auditAction().trim());
      if (this.auditTargetType().trim())
        params = params.set('targetType', this.auditTargetType().trim());
      if (this.auditActorId().trim()) params = params.set('actorId', this.auditActorId().trim());

      const logs = await firstValueFrom(
        this.http.get<AuditLog[]>(`${this.organizationUrl}/audit-logs`, {
          ...this.options,
          params,
        }),
      );
      this.auditLogs.set(logs);
    } catch (error) {
      this.error.set(this.requestError(error, 'Could not load audit logs.'));
    } finally {
      this.loading.set(false);
    }
  }

  metadataPreview(metadata: string): string {
    if (!metadata) return 'No additional details';
    try {
      return JSON.stringify(JSON.parse(metadata), null, 2);
    } catch {
      return metadata;
    }
  }

  private requestError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 401) return 'Your session has expired. Please sign in again.';
      if (error.status === 403) return 'You do not have permission to perform this action.';
      if (error.status === 409) return 'A record with these details already exists.';
      if (typeof error.error?.message === 'string') return error.error.message;
      if (error.status) return `${fallback} The API returned HTTP ${error.status}.`;
    }
    return fallback;
  }
}
