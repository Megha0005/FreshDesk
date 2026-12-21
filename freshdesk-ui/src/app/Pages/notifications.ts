// notifications.ts — the emails and SMS our system "sent" about tickets.
//   Customer: only the messages sent to me.   Staff: all messages, including the ones to the support team.
// Calls: GET /api/notifications   (Notifications.Api decides what I may see from my token)
// Tickets.Api creates these messages when a ticket is created, replied to, or its status changes.

import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService, AppNotification, errorText, utc } from '../api.service';

@Component({
  selector: 'app-notifications',
  imports: [DatePipe, RouterLink],
  template: `
    <div class="title-row">
      <div>
        <h2>{{ api.isStaff() ? '📬 Notifications Sent' : '📬 My Notifications' }}</h2>
        <p class="hint">
          {{ api.isStaff()
              ? 'Every email and SMS sent by the system. Urgent tickets also get SMS alerts.'
              : 'All emails and SMS we sent you about your tickets.' }}
        </p>
      </div>
      <button class="light" (click)="load()">↻ Refresh</button>
    </div>
    <p class="error">{{ error() }}</p>

    <div class="notifications-container">
      @for (n of list(); track n.id) {
        <div class="notif" [class.sms]="n.channel === 'SMS'">
          <div class="notif-icon {{ n.channel }}">{{ n.channel === 'SMS' ? '📱' : '✉️' }}</div>
          <div class="notif-body">
            <div class="notif-top">
              <b>{{ n.subject }}</b>
              <div class="notif-badges">
                <span class="badge {{ n.channel }}">{{ n.channel }}</span>
                @if (api.isStaff()) { <span class="role">to {{ n.to }}</span> }
              </div>
            </div>
            <p class="notif-message">{{ n.message }}</p>
            <div class="notif-footer">
              <small class="hint">{{ utc(n.createdAt) | date: 'dd MMM yyyy, h:mm a' }}</small>
              <a [routerLink]="['/tickets', n.ticketId]" class="notif-link">View ticket #{{ n.ticketId}} →</a>
            </div>
          </div>
        </div>
      } @empty {
        <div class="empty-state">
          <div class="empty-icon">📭</div>
          <h3>No notifications yet</h3>
          <p>When you raise or reply to a ticket, notifications will appear here.</p>
          <a routerLink="/my-tickets" class="button">Create First Ticket</a>
        </div>
      }
    </div>
  `,
  styles: [`
    :host {
      display: block;
    }

    .title-row {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 20px;
      flex-wrap: wrap;
      margin-bottom: 20px;
    }

    .title-row h2 {
      margin: 0;
    }

    .title-row .hint {
      margin-top: 4px;
    }

    .notifications-container {
      display: flex;
      flex-direction: column;
      gap: 12px;
      animation: fadeIn 0.3s ease-out;
    }

    .notif-badges {
      display: flex;
      gap: 8px;
      flex-wrap: wrap;
    }

    .notif-message {
      margin: 10px 0;
      line-height: 1.6;
      color: var(--text-secondary);
    }

    .notif-footer {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 12px;
      margin-top: 10px;
      flex-wrap: wrap;
    }

    .notif-link {
      color: var(--brand);
      font-weight: 600;
      text-decoration: none;
      transition: all var(--transition);
      display: inline-flex;
      align-items: center;
      gap: 4px;
    }

    .notif-link:hover {
      color: var(--brand-hover);
      transform: translateX(2px);
    }

    .notif.sms {
      border-left-color: var(--warning);
    }

    .empty-state {
      text-align: center;
      padding: 60px 24px;
      background: var(--surface-muted);
      border-radius: var(--radius-lg);
    }

    .empty-icon {
      font-size: 64px;
      margin-bottom: 16px;
      animation: pulse 2s infinite;
    }

    .empty-state h3 {
      margin: 16px 0 8px;
      color: var(--text);
    }

    .empty-state p {
      color: var(--text-secondary);
      margin-bottom: 24px;
    }

    @keyframes fadeIn {
      from {
        opacity: 0;
        transform: translateY(8px);
      }
      to {
        opacity: 1;
        transform: translateY(0);
      }
    }
  `]
})
export class NotificationsPage {
  api = inject(ApiService);
  utc = utc;
  list = signal<AppNotification[]>([]);
  error = signal('');

  constructor() { this.load(); }

  load() {
    this.api.getNotifications().subscribe({
      next: l => { this.list.set(l); this.error.set(''); },
      error: err => this.error.set(errorText(err))
    });
  }
}
