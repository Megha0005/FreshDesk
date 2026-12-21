// admin-users.ts — ADMIN area: see all users, add Agents/Admins, remove users.
// Calls: GET/POST/DELETE /api/auth/users → Gateway → Auth.Api ([Authorize(Roles = "Admin")])

import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, AppUser, errorText } from '../api.service';

@Component({
  selector: 'app-admin-users',
  imports: [DatePipe, FormsModule],
  template: `
    <h2>Users</h2>
    <p [class]="isError() ? 'error' : 'message'">{{ message() }}</p>

    <form class="card narrow" (ngSubmit)="create()">
      <h3>Add a staff user</h3>
      <label>Name <input name="name" [(ngModel)]="form.name" required /></label>
      <label>Email <input name="email" [(ngModel)]="form.email" type="email" required /></label>
      <label>Password (min. 6) <input name="password" [(ngModel)]="form.password" type="password" required /></label>
      <label>Role
        <select name="role" [(ngModel)]="form.role">
          <option>Agent</option><option>Admin</option>
        </select>
      </label>
      <button type="submit">Add user</button>
      <p class="hint">Customers are not added here: they sign up themselves.</p>
    </form>

    <table>
      <tr><th>#</th><th>Name</th><th>Email</th><th>Role</th><th>Contact #</th><th>Since</th><th></th></tr>
      @for (u of users(); track u.id) {
        <tr>
          <td>{{ u.id }}</td>
          <td>{{ u.name }}</td>
          <td>{{ u.email }}</td>
          <td><span class="role">{{ u.role }}</span></td>
          <td>{{ u.contactId ?? '–' }}</td>
          <td>{{ u.createdAt + 'Z' | date: 'dd MMM yyyy' }}</td>
          <td><button class="small danger" (click)="remove(u)">Remove</button></td>
        </tr>
      }
    </table>
  `
})
export class AdminUsersPage {
  private api = inject(ApiService);
  users = signal<AppUser[]>([]);
  message = signal('');
  isError = signal(false);
  form = { name: '', email: '', password: '', role: 'Agent' };

  constructor() { this.load(); }

  load() {
    this.api.getUsers().subscribe({
      next: list => this.users.set(list),
      error: err => this.show(errorText(err), true)
    });
  }

  create() {
    this.api.createUser(this.form).subscribe({
      next: u => {
        this.show(`${u.role} ${u.name} added.`, false);
        this.form = { name: '', email: '', password: '', role: 'Agent' };
        this.load();
      },
      error: err => this.show(errorText(err), true)
    });
  }

  remove(u: AppUser) {
    if (!confirm(`Remove ${u.name}? They can no longer log in.`)) return;
    this.api.deleteUser(u.id).subscribe({
      next: () => { this.show(`${u.name} removed.`, false); this.load(); },
      error: err => this.show(errorText(err), true)   // e.g. "400: You cannot delete yourself."
    });
  }

  private show(text: string, error: boolean) {
    this.message.set(text);
    this.isError.set(error);
  }
}
