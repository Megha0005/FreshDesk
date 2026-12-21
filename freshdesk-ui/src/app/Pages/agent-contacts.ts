// agent-contacts.ts — AGENT area: contacts list, search, create, edit. Delete = Admin only.
// Calls: GET/POST/PUT/DELETE /api/contacts → Gateway → Contacts.Api

import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, Contact, errorText } from '../api.service';

@Component({
  selector: 'app-agent-contacts',
  imports: [FormsModule],
  template: `
    <div class="title-row">
      <h2>Contacts</h2>
      <button (click)="edit(null)">+ New contact</button>
    </div>
    <p [class]="isError() ? 'error' : 'message'">{{ message() }}</p>

    <div class="toolbar">
      <input name="search" [(ngModel)]="search" (ngModelChange)="load()" placeholder="Search name, email or company…" />
    </div>

    @if (showForm()) {
      <form class="card narrow" (ngSubmit)="save()">
        <h3>{{ form.id ? 'Edit contact #' + form.id : 'New contact' }}</h3>
        <label>Name <input name="name" [(ngModel)]="form.name" required /></label>
        <label>Email <input name="email" [(ngModel)]="form.email" type="email" required /></label>
        <label>Phone <input name="phone" [(ngModel)]="form.phone" /></label>
        <label>Company <input name="company" [(ngModel)]="form.company" /></label>
        <div class="row">
          <button type="submit">Save</button>
          <button type="button" class="light" (click)="showForm.set(false)">Cancel</button>
        </div>
      </form>
    }

    <table>
      <tr><th>#</th><th>Name</th><th>Email</th><th>Phone</th><th>Company</th><th></th></tr>
      @for (c of contacts(); track c.id) {
        <tr>
          <td>{{ c.id }}</td>
          <td><b>{{ c.name }}</b></td>
          <td>{{ c.email }}</td>
          <td>{{ c.phone }}</td>
          <td>{{ c.company }}</td>
          <td class="actions">
            <button class="small" (click)="edit(c)">Edit</button>
            @if (api.role() === 'Admin') {
              <button class="small danger" (click)="remove(c)">Delete</button>
            }
          </td>
        </tr>
      } @empty {
        <tr><td colspan="6">No contacts found.</td></tr>
      }
    </table>
  `
})
export class AgentContactsPage {
  api = inject(ApiService);
  contacts = signal<Contact[]>([]);
  showForm = signal(false);
  message = signal('');
  isError = signal(false);
  search = '';
  form: Contact = this.empty();

  constructor() { this.load(); }

  private empty(): Contact { return { id: 0, name: '', email: '', phone: '', company: '' }; }

  load() {
    this.api.getContacts(this.search).subscribe({
      next: list => this.contacts.set(list),
      error: err => this.show(errorText(err), true)
    });
  }

  // null = new contact, otherwise copy the row into the form
  edit(c: Contact | null) {
    this.form = c ? { ...c } : this.empty();
    this.showForm.set(true);
  }

  // id 0 → POST (create), otherwise PUT (update)
  save() {
    const call = this.form.id ? this.api.updateContact(this.form) : this.api.createContact(this.form);
    call.subscribe({
      next: () => { this.show('Contact saved.', false); this.showForm.set(false); this.load(); },
      error: err => this.show(errorText(err), true)
    });
  }

  // DELETE — Contacts.Api allows it only for Admin (an Agent would get 403)
  remove(c: Contact) {
    if (!confirm(`Delete ${c.name}? Their old tickets keep the name copy.`)) return;
    this.api.deleteContact(c.id).subscribe({
      next: () => { this.show('Contact deleted.', false); this.load(); },
      error: err => this.show(errorText(err), true)
    });
  }

  private show(text: string, error: boolean) {
    this.message.set(text);
    this.isError.set(error);
  }
} console.log("Hello World!")
