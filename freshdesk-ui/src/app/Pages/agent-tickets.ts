// agent-tickets.ts — Interactive AGENT desk with status filter pills & priority badges.
import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, Contact, Ticket, errorText, utc } from '../api.service';

@Component({
  selector: 'app-agent-tickets',
  imports: [DatePipe, FormsModule, RouterLink],
  template: `
    <div class="title-row">
      <div>
        <h2>All tickets</h2>
        <span class="hint">Showing {{ tickets().length }} ticket{{ tickets().length === 1 ? '' : 's' }}</span>
      </div>
      <div class="row">
        <button class="light" (click)="load()">↻ Refresh</button>
        <button (click)="openForm()">+ New ticket</button>
      </div>
    </div>

    <p [class]="isError() ? 'error' : 'message'">{{ message() }}</p>

    <div class="chips">
      @for (s of statuses; track s) {
        <button type="button" class="chip" [class.active]="status === s" (click)="setStatus(s)">
          {{ s || 'All' }}
        </button>
      }
    </div>

    <div class="toolbar">
      <input name="search" [(ngModel)]="search" (ngModelChange)="load()" placeholder="Search subject, description or contact…" />
    </div>

    @if (showForm()) {
      <form class="card narrow" (ngSubmit)="create()">
        <h3>New ticket for a contact</h3>
        <label>Contact
          <select name="contactId" [(ngModel)]="form.contactId" required>
            @for (c of contacts(); track c.id) {
              <option [ngValue]="c.id">{{ c.name }} ({{ c.email }})</option>
            }
          </select>
        </label>
        <label>Subject <input name="subject" [(ngModel)]="form.subject" required /></label>
        <label>Description <textarea name="description" [(ngModel)]="form.description" rows="3"></textarea></label>
        <label>Priority
          <select name="priority" [(ngModel)]="form.priority">
            <option>Low</option><option>Medium</option><option>High</option><option>Urgent</option>
          </select>
        </label>
        <div class="row">
          <button type="submit">Save</button>
          <button type="button" class="light" (click)="showForm.set(false)">Cancel</button>
        </div>
      </form>
    }

    <table>
      <tr><th>#</th><th>Subject</th><th>Contact</th><th>Status</th><th>Priority</th><th>Updated</th></tr>
      @for (t of tickets(); track t.id) {
        <tr>
          <td><span class="hint">#{{ t.id }}</span></td>
          <td><a [routerLink]="['/tickets', t.id]">{{ t.subject }}</a></td>
          <td>{{ t.contactName }}</td>
          <td><span class="badge {{ t.status }}">{{ t.status }}</span></td>
          <td><span class="badge prio {{ t.priority }}">{{ t.priority }}</span></td>
          <td class="hint">{{ utc(t.updatedAt) | date: 'dd MMM, h:mm a' }}</td>
        </tr>
      } @empty {
        <tr><td colspan="6" class="hint">No tickets match this filter.</td></tr>
      }
    </table>
  `
})
export class AgentTicketsPage {
  private api = inject(ApiService);
  utc = utc;
  statuses = ['', 'Open', 'Pending', 'Resolved', 'Closed'];
  tickets = signal<Ticket[]>([]);
  contacts = signal<Contact[]>([]);
  showForm = signal(false);
  message = signal('');
  isError = signal(false);
  search = '';
  status = '';
  form = { contactId: 0, subject: '', description: '', priority: 'Medium' };

  constructor() { this.load(); }

  setStatus(s: string) {
    this.status = s;
    this.load();
  }

  load() {
    this.api.getTickets(this.search, this.status).subscribe({
      next: list => this.tickets.set(list),
      error: err => this.show(errorText(err), true)
    });
  }

  openForm() {
    this.api.getContacts().subscribe({
      next: list => {
        this.contacts.set(list);
        this.form = { contactId: list[0]?.id ?? 0, subject: '', description: '', priority: 'Medium' };
        this.showForm.set(true);
      },
      error: err => this.show('Could not load contacts: ' + errorText(err), true)
    });
  }

  create() {
    this.api.createTicket(this.form).subscribe({
      next: t => {
        this.show(`Ticket #${t.id} created.`, false);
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
