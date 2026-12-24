import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

interface AppNotification { id: string; title: string; message: string; isRead: boolean; createdAt: string; }

@Component({
  selector: 'app-notifications',
  imports: [DatePipe],
  templateUrl: './notifications.html',
  styleUrl: './notifications.css',
})
export class Notifications implements OnInit {
  private readonly http = inject(HttpClient);
  readonly organizationId = input.required<string>();
  readonly accessToken = input.required<string>();
  readonly notifications = signal<AppNotification[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');

  private get options() { return { headers: { Authorization: `Bearer ${this.accessToken()}` } }; }
  ngOnInit(): void { void this.load(); }

  async load(): Promise<void> {
    this.loading.set(true);
    try {
      this.notifications.set(await firstValueFrom(this.http.get<AppNotification[]>(`/api/organizations/${this.organizationId()}/notifications`, this.options)));
    } catch { this.error.set('Could not load notifications.'); }
    finally { this.loading.set(false); }
  }

  async markRead(notification: AppNotification): Promise<void> {
    await firstValueFrom(this.http.patch(`/api/organizations/${this.organizationId()}/notifications/${notification.id}/read`, {}, this.options));
    await this.load();
  }
}
