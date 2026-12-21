// api.service.ts — the ONLY file that calls the server, so pages never write URLs themselves.
// Every URL starts with /api. "ng serve" forwards /api to the GATEWAY (proxy.conf.json),
// and the gateway sends it on: /api/auth → Auth.Api, /api/contacts → Contacts.Api, /api/tickets → Tickets.Api.

import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';

// ---------- JSON shapes (same fields as the C# classes) ----------

export interface LoginResponse {      // Auth.Api: LoginResponse
  token: string;
  name: string;
  email: string;
  role: 'Customer' | 'Agent' | 'Admin';
  contactId: number | null;
}

export interface Ticket {             // Tickets.Api: Ticket
  id: number;
  subject: string;
  description: string | null;
  status: string;                     // Open, Pending, Resolved, Closed
  priority: string;                   // Low, Medium, High, Urgent
  contactId: number;
  contactName: string;
  createdAt: string;
  updatedAt: string;
}

export interface Reply {              // Tickets.Api: TicketReply
  id: number;
  ticketId: number;
  authorName: string;
  authorRole: string;
  message: string;
  createdAt: string;
}

export interface Contact {            // Contacts.Api: Contact
  id: number;
  name: string;
  email: string;
  phone: string | null;
  company: string | null;
}

export interface AppUser {            // Auth.Api: UserDto
  id: number;
  name: string;
  email: string;
  role: string;
  contactId: number | null;
  createdAt: string;
}

export interface Article {            // Knowledge.Api: Article
  id: number;
  title: string;
  category: string;
  summary: string;
  body: string;
  views: number;
  createdBy: string;
  createdAt: string;
  updatedAt: string;
}

export interface AppNotification {    // Notifications.Api: Notification
  id: number;
  event: string;                      // TicketCreated, TicketReplied, TicketStatusChanged
  ticketId: number;
  contactId: number;                  // 0 = sent to the support team
  to: string;
  channel: string;                    // Email or SMS
  subject: string;
  message: string;
  createdAt: string;
}

export interface Attachment {         // Attachments.Api: Attachment
  id: number;
  ticketId: number;
  fileName: string;
  contentType: string;
  size: number;                       // bytes
  uploadedBy: string;
  uploadedByRole: string;
  uploadedAt: string;
}

export interface Report {             // Reports.Api: Summary
  total: number;
  open: number;
  unanswered: number;                 // tickets nobody from staff has answered yet
  avgFirstReplyMinutes: number;
  byStatus: { name: string; value: number }[];
  byPriority: { name: string; value: number }[];
  agents: { name: string; replies: number; tickets: number }[];
  last7Days: { day: string; created: number }[];
}

// The API saves UTC time, but SQL Server returns it without the "Z". Add it back for the date pipe.
export const utc = (s: string) => (s.endsWith('Z') ? s : s + 'Z');

@Injectable({ providedIn: 'root' })                     // ONE shared copy for the whole app
export class ApiService {
  private http = inject(HttpClient);

  // ---------- who is logged in ----------
  // Saved in localStorage so a page refresh keeps you logged in.
  user = signal<LoginResponse | null>(JSON.parse(localStorage.getItem('user') ?? 'null'));
  role = computed(() => this.user()?.role ?? '');                     // '' / Customer / Agent / Admin
  isStaff = computed(() => this.role() === 'Agent' || this.role() === 'Admin');

  // ---------- AUTH (Auth.Api) ----------
  // POST /api/auth/login → { token, name, email, role, contactId }
  login(email: string, password: string) {
    return this.http.post<LoginResponse>('/api/auth/login', { email, password });
  }

  // POST /api/auth/signup → a new CUSTOMER account (Auth.Api also creates the contact)
  signup(data: { name: string; email: string; password: string; phone: string; company: string }) {
    return this.http.post<LoginResponse>('/api/auth/signup', data);
  }

  // Keep the token + user. The interceptor sends the token with every call from now on.
  saveLogin(res: LoginResponse) {
    localStorage.setItem('token', res.token);
    localStorage.setItem('user', JSON.stringify(res));
    this.user.set(res);                                                // the menu changes now
  }

  // Logout = forget the token. No server call: the server keeps no session.
  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.user.set(null);
  }

  // Admin: GET/POST/DELETE /api/auth/users
  getUsers() { return this.http.get<AppUser[]>('/api/auth/users'); }
  createUser(u: { name: string; email: string; password: string; role: string }) {
    return this.http.post<AppUser>('/api/auth/users', u);
  }
  deleteUser(id: number) { return this.http.delete(`/api/auth/users/${id}`); }

  // ---------- TICKETS (Tickets.Api) ----------
  // Customers get only their own tickets: Tickets.Api filters by the token, not the page.
  getTickets(search = '', status = '') {
    return this.http.get<Ticket[]>('/api/tickets', { params: { search, status } });
  }
  getTicket(id: number) { return this.http.get<Ticket>(`/api/tickets/${id}`); }
  createTicket(t: Partial<Ticket>) { return this.http.post<Ticket>('/api/tickets', t); }
  updateTicket(t: Ticket) { return this.http.put(`/api/tickets/${t.id}`, t); }          // Agent/Admin
  deleteTicket(id: number) { return this.http.delete(`/api/tickets/${id}`); }          // Admin
  getReplies(id: number) { return this.http.get<Reply[]>(`/api/tickets/${id}/replies`); }
  addReply(id: number, message: string) {
    return this.http.post<Reply>(`/api/tickets/${id}/replies`, { message });
  }

  // ---------- CONTACTS (Contacts.Api) — Agent/Admin ----------
  getContacts(search = '') {
    return this.http.get<Contact[]>('/api/contacts', { params: { search } });
  }
  createContact(c: Partial<Contact>) { return this.http.post<Contact>('/api/contacts', c); }
  updateContact(c: Contact) { return this.http.put(`/api/contacts/${c.id}`, c); }
  deleteContact(id: number) { return this.http.delete(`/api/contacts/${id}`); }        // Admin

  // ---------- NOTIFICATIONS (Notifications.Api) ----------
  // Customer: only messages sent to me. Staff: all. (The server decides from the token.)
  getNotifications(ticketId?: number) {
    return this.http.get<AppNotification[]>('/api/notifications',
      { params: ticketId ? { ticketId } : {} });
  }

  // ---------- ATTACHMENTS (Attachments.Api) ----------
  getAttachments(ticketId: number) {
    return this.http.get<Attachment[]>('/api/attachments', { params: { ticketId } });
  }

  // A file goes as multipart FormData. Do NOT set Content-Type: the browser adds it with the boundary.
  uploadAttachment(ticketId: number, file: File) {
    const form = new FormData();
    form.append('ticketId', String(ticketId));
    form.append('file', file);
    return this.http.post<Attachment>('/api/attachments', form);
  }

  // A plain <a href> cannot send the token, so we download the bytes (blob) with the interceptor.
  downloadAttachment(id: number) {
    return this.http.get(`/api/attachments/${id}/download`, { responseType: 'blob' });
  }
  deleteAttachment(id: number) { return this.http.delete(`/api/attachments/${id}`); }

  // ---------- KNOWLEDGE (Knowledge.Api) — help articles ----------
  // Everyone logged in can read. Agent/Admin write. Admin deletes.
  getArticles(search = '', category = '') {
    return this.http.get<Article[]>('/api/articles', { params: { search, category } });
  }
  getArticle(id: number) { return this.http.get<Article>(`/api/articles/${id}`); }   // adds 1 view
  getCategories() { return this.http.get<string[]>('/api/articles/categories'); }
  createArticle(a: Partial<Article>) { return this.http.post<Article>('/api/articles', a); }
  updateArticle(a: Article) { return this.http.put(`/api/articles/${a.id}`, a); }
  deleteArticle(id: number) { return this.http.delete(`/api/articles/${id}`); }

  // ---------- REPORTS (Reports.Api) — Agent/Admin ----------
  getReport() { return this.http.get<Report>('/api/reports/summary'); }
}

// Turns an HTTP error into one readable line: "403: Forbidden" or "400: Subject is required."
export function errorText(err: any): string {
  const body = err?.error;
  const text = typeof body === 'string' ? body : body?.title ?? err?.statusText ?? 'error';
  return `${err?.status ?? ''}: ${text}`;
}
