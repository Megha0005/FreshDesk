// my-tickets.ts — CUSTOMER area: my tickets + raise a new one.
// Calls: GET /api/tickets  (Tickets.Api returns ONLY my tickets: it reads contactId from my token)
//        POST /api/tickets (Tickets.Api sets the contact from my token, not from this page)
//        GET /api/articles?search=  (Knowledge.Api: "suggested articles" while typing the subject)

import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, Article, Ticket, errorText, utc } from '../api.service';

@Component({
  selector: 'app-my-tickets',
  imports: [DatePipe, FormsModule, RouterLink],
  template: `
    <div class="title-row">
      <div>
        <h2>My Support Tickets</h2>
        <p class="hint">Track all your support requests and replies in one place</p>
      </div>
      <button (click)="showForm.set(!showForm())">{{ showForm() ? '✕ Cancel' : '+ New Ticket' }}</button>
    </div>
    <p [class]="isError() ? 'error' : 'message'">{{ message() }}</p>

    @if (showForm()) {
      <form class="card form-card" (ngSubmit)="create()">
        <h3>🎫 Raise a New Support Ticket</h3>
        <label>Subject
          <input name="subject" [(ngModel)]="form.subject" (ngModelChange)="suggest()" placeholder="Describe your issue briefly..." required />
        </label>
        <!-- While typing, Knowledge.Api looks for help articles that may already answer the question -->
        @if (suggestions().length) {
          <div class="suggest">
            <b>💡 These articles may already help:</b>
            @for (a of suggestions(); track a.id) {
              <a [routerLink]="['/help']" [queryParams]="{ open: a.id }" target="_blank">{{ a.title }}</a>
            }
          </div>
        }
        <label>Describe the problem
          <textarea name="description" [(ngModel)]="form.description" placeholder="Provide more details to help us fix it faster..." rows="3"></textarea>
        </label>
        <label>How urgent?
          <select name="priority" [(ngModel)]="form.priority">
            <option value="Low">🟢 Low - No rush</option>
            <option value="Medium" selected>🟡 Medium - Normal</option>
            <option value="High">🔴 High - Important</option>
            <option value="Urgent">⚠️ Urgent - Blocking work</option>
          </select>
        </label>
        <div class="form-actions">
          <button type="submit">Send Ticket</button>
          <button type="button" class="light" (click)="showForm.set(false)">Cancel</button>
        </div>
      </form>
    }

    <div class="tickets-container">
      @if (tickets().length > 0) {
        <table>
          <tr>
            <th>#</th>
            <th>Subject</th>
            <th>Status</th>
            <th>Priority</th>
            <th>Last Update</th>
          </tr>
          @for (t of tickets(); track t.id) {
            <tr class="ticket-row" (click)="navToTicket(t.id)">
              <td class="ticket-id">#{{ t.id }}</td>
              <td><a [routerLink]="['/tickets', t.id]" class="ticket-link">{{ t.subject }}</a></td>
              <td><span class="badge {{ t.status }}">{{ t.status }}</span></td>
              <td class="priority-{{ t.priority }}">{{ t.priority }}</td>
              <td class="hint">{{ utc(t.updatedAt) | date: 'dd MMM, h:mm a' }}</td>
            </tr>
          }
        </table>
      } @else {
        <div class="empty-state">
          <div class="empty-icon">📭</div>
          <h3>No tickets yet</h3>
          <p>Raise your first support ticket to get help from our team.</p>
          <button (click)="showForm.set(true)">Create First Ticket</button>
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
      align-items: center;
      gap: 20px;
      flex-wrap: wrap;
      margin-bottom: 20px;
    }

    .title-row h2 {
      margin: 0;
    }

    .hint {
      margin: 4px 0 0;
    }

    .form-card {
      max-width: 600px;
      margin-bottom: 24px;
      animation: slideInDown 0.3s ease-out;
    }

    .form-actions {
      display: flex;
      gap: 10px;
      justify-content: flex-start;
      margin-top: 16px;
    }

    .tickets-container {
      animation: fadeIn 0.3s ease-out;
    }

    .ticket-row {
      cursor: pointer;
      transition: background-color var(--transition);
    }

    .ticket-row:hover {
      background-color: var(--surface-muted);
    }

    .ticket-row:hover .ticket-link {
      color: var(--brand-hover);
      text-decoration: underline;
    }

    .ticket-id {
      font-weight: 600;
      color: var(--brand);
    }

    .ticket-link {
      color: var(--brand);
      text-decoration: none;
      transition: color var(--transition);
      font-weight: 500;
    }

    .ticket-link:hover {
      text-decoration: underline;
    }

    .priority-Low {
      color: #10b981;
    }

    .priority-Medium {
      color: #f59e0b;
    }

    .priority-High {
      color: #ef4444;
    }

    .priority-Urgent {
      color: #dc2626;
      font-weight: 600;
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

    @keyframes slideInDown {
      from {
        opacity: 0;
        transform: translateY(-10px);
      }
      to {
        opacity: 1;
        transform: translateY(0);
      }
    }
  `]
})
export class MyTicketsPage {
  private api = inject(ApiService);
  utc = utc;
  tickets = signal<Ticket[]>([]);
  suggestions = signal<Article[]>([]);     // help articles found for the subject (Knowledge.Api)
  private timer: any;
  showForm = signal(false);
  message = signal('');
  isError = signal(false);
  form = { subject: '', description: '', priority: 'Medium' };

  constructor() { this.load(); }

  load() {
    this.api.getTickets().subscribe(list => this.tickets.set(list));
  }

  navToTicket(id: number) {
    // Navigation handled by click on the link, but this provides alternative navigation
  }

  // GET /api/articles?search=<subject>  — waits 0.4 s after the last key, so we do not call on every letter.
  // If Knowledge.Api is down we just show no suggestions: the form still works.
  suggest() {
    clearTimeout(this.timer);
    const text = this.form.subject.trim();
    if (text.length < 4) { this.suggestions.set([]); return; }
    this.timer = setTimeout(() => {
      this.api.getArticles(text).subscribe({
        next: list => this.suggestions.set(list.slice(0, 3)),
        error: () => this.suggestions.set([])
      });
    }, 400);
  }

  create() {
    this.api.createTicket(this.form).subscribe({
      next: t => {
        this.show(`✅ Ticket #${t.id} created! We'll reply soon.`, false);
        this.suggestions.set([]);
        this.form = { subject: '', description: '', priority: 'Medium' };
        this.showForm.set(false);
        this.load();
      },
      error: err => this.show(errorText(err), true)
    });
  }

  private show(text: string, error: boolean) {
    this.message.set(text);
    this.isError.set(error);
  }
}
