// ticket-detail.ts — ONE ticket and its conversation. Used by customers AND staff.
//   Everyone:     read the ticket + replies, add a reply
//   Agent/Admin:  also change status and priority
//   Admin:        also delete the ticket
// Calls: GET  /api/tickets/7, GET/POST /api/tickets/7/replies,
//        PUT  /api/tickets/7 (staff), DELETE /api/tickets/7 (admin)
//        GET/POST/DELETE /api/attachments (files on the ticket)  ·  GET /api/notifications?ticketId=7 (staff)

import { Component, inject, input, signal, OnInit } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, AppNotification, Attachment, Reply, Ticket, errorText, utc } from '../api.service';
import { homeFor } from '../auth.guard';

@Component({
  selector: 'app-ticket-detail',
  imports: [DatePipe, FormsModule, RouterLink],
  template: `
    <a [routerLink]="back()">← Back</a>
    <p [class]="isError() ? 'error' : 'message'">{{ message() }}</p>

    @if (ticket(); as t) {
      <div class="card">
        <h2>#{{ t.id }} {{ t.subject }}</h2>
        <p>{{ t.description }}</p>
        <p class="hint">
          From <b>{{ t.contactName }}</b> · opened {{ utc(t.createdAt) | date: 'dd MMM yyyy, h:mm a' }}
        </p>
        @if (api.isStaff()) {
          <!-- Staff only: change status / priority -->
          <div class="row">
            <label>Status
              <select name="status" [(ngModel)]="status">
                <option>Open</option><option>Pending</option><option>Resolved</option><option>Closed</option>
              </select>
            </label>
            <label>Priority
              <select name="priority" [(ngModel)]="priority">
                <option>Low</option><option>Medium</option><option>High</option><option>Urgent</option>
              </select>
            </label>
            <button (click)="save(t)">Save</button>
            @if (api.role() === 'Admin') {
              <button class="danger" (click)="remove(t)">Delete ticket</button>
            }
          </div>
        } @else {
          <p>Status: <span class="badge {{ t.status }}">{{ t.status }}</span> · Priority: {{ t.priority }}</p>
        }
      </div>

      <!-- Files on this ticket: Attachments.Api -->
      <h3>Attachments</h3>
      <div class="card">
        @for (f of files(); track f.id) {
          <div class="file">
            <span class="file-icon">{{ icon(f.fileName) }}</span>
            <div class="file-info">
              <b>{{ f.fileName }}</b>
              <small class="hint">{{ size(f.size) }} · {{ f.uploadedBy }} · {{ utc(f.uploadedAt) | date: 'dd MMM, h:mm a' }}</small>
            </div>
            <button class="small light" (click)="download(f)">Download</button>
            @if (api.isStaff() || f.uploadedBy === api.user()?.name) {
              <button class="small danger" (click)="removeFile(f)">Delete</button>
            }
          </div>
        } @empty {
          <p class="hint">No files yet. A screenshot often helps us fix things faster.</p>
        }
        <div class="upload">
          <input type="file" #picker (change)="chosen($event)" accept=".png,.jpg,.jpeg,.gif,.pdf,.txt,.log,.docx" />
          <button (click)="upload(picker)" [disabled]="!file">⬆ Upload</button>
          <small class="hint">png, jpg, gif, pdf, txt, log, docx · max 5 MB</small>
        </div>
      </div>

      <h3>Conversation</h3>
      @for (r of replies(); track r.id) {
        <div class="reply" [class.staff]="r.authorRole !== 'Customer'">
          <b>{{ r.authorName }}</b> <span class="role">{{ r.authorRole }}</span>
          <small>{{ utc(r.createdAt) | date: 'dd MMM, h:mm a' }}</small>
          <p>{{ r.message }}</p>
        </div>
      } @empty {
        <p class="hint">No replies yet.</p>
      }

      <form class="card" (ngSubmit)="reply(t)">
        <label>Your reply <textarea name="text" [(ngModel)]="text" rows="3" required></textarea></label>
        <button type="submit">Send reply</button>
      </form>

      <!-- Staff only: the emails and SMS sent for this ticket (Notifications.Api) -->
      @if (api.isStaff()) {
        <h3>Notifications sent for this ticket</h3>
        @for (n of notifications(); track n.id) {
          <div class="notif small">
            <div class="notif-icon {{ n.channel }}">{{ n.channel === 'SMS' ? '📱' : '✉' }}</div>
            <div class="notif-body">
              <b>{{ n.subject }}</b> <span class="role">to {{ n.to }}</span>
              <small class="hint">{{ utc(n.createdAt) | date: 'dd MMM, h:mm a' }}</small>
            </div>
          </div>
        } @empty {
          <p class="hint">Nothing sent yet.</p>
        }
      }
    }
  `
})
export class TicketDetailPage implements OnInit {
  api = inject(ApiService);
  private router = inject(Router);
  utc = utc;
  id = input.required<string>();           // from the URL /tickets/:id (withComponentInputBinding)
  ticket = signal<Ticket | null>(null);
  replies = signal<Reply[]>([]);
  files = signal<Attachment[]>([]);                // Attachments.Api
  notifications = signal<AppNotification[]>([]);   // Notifications.Api (staff only)
  file: File | null = null;                        // the file chosen in the upload box
  message = signal('');
  isError = signal(false);
  status = '';                             // staff dropdowns
  priority = '';
  text = '';                               // the reply box

  ngOnInit() { this.load(); }

  back() { return homeFor(this.api.role()); }

  load() {
    const id = Number(this.id());
    this.api.getTicket(id).subscribe({
      next: t => {
        this.status = t.status;
        this.priority = t.priority;
        this.ticket.set(t);                // signal change → the screen redraws (incl. the dropdowns)
      },
      error: err => this.show(errorText(err), true)   // someone else's ticket → 404
    });
    this.api.getReplies(id).subscribe(list => this.replies.set(list));
    this.loadFiles();
    if (this.api.isStaff())
      this.api.getNotifications(id).subscribe(list => this.notifications.set(list));
  }

  // ---------- attachments (Attachments.Api) ----------
  loadFiles() {
    this.api.getAttachments(Number(this.id())).subscribe({
      next: list => this.files.set(list),
      error: err => this.show('Files: ' + errorText(err), true)   // 503 when Attachments.Api is down
    });
  }

  chosen(event: Event) {
    this.file = (event.target as HTMLInputElement).files?.[0] ?? null;
  }

  upload(picker: HTMLInputElement) {
    if (!this.file) return;
    this.api.uploadAttachment(Number(this.id()), this.file).subscribe({
      next: () => {
        this.show('File uploaded.', false);
        this.file = null;
        picker.value = '';                          // empty the file box
        this.loadFiles();
      },
      error: err => this.show(errorText(err), true)
    });
  }

  // The token is needed, so we fetch the bytes ourselves and save them as a file.
  download(f: Attachment) {
    this.api.downloadAttachment(f.id).subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = f.fileName;
        link.click();
        URL.revokeObjectURL(url);
      },
      error: err => this.show(errorText(err), true)
    });
  }

  removeFile(f: Attachment) {
    if (!confirm(`Delete ${f.fileName}?`)) return;
    this.api.deleteAttachment(f.id).subscribe({
      next: () => this.loadFiles(),
      error: err => this.show(errorText(err), true)
    });
  }

  // 1536 → "1.5 KB"
  size(bytes: number) {
    return bytes < 1024 ? `${bytes} B`
      : bytes < 1048576 ? `${(bytes / 1024).toFixed(1)} KB`
        : `${(bytes / 1048576).toFixed(1)} MB`;
  }

  icon(name: string) {
    const ext = name.split('.').pop()?.toLowerCase() ?? '';
    return ['png', 'jpg', 'jpeg', 'gif'].includes(ext) ? '🖼' : ext === 'pdf' ? '📕' : ext === 'docx' ? '📘' : '📄';
  }

  // Staff: PUT /api/tickets/7 with the new status/priority
  save(t: Ticket) {
    this.api.updateTicket({ ...t, status: this.status, priority: this.priority }).subscribe({
      next: () => { this.show('Saved.', false); this.load(); },
      error: err => this.show(errorText(err), true)
    });
  }

  // Admin: DELETE /api/tickets/7
  remove(t: Ticket) {
    if (!confirm(`Delete ticket #${t.id}?`)) return;
    this.api.deleteTicket(t.id).subscribe({
      next: () => this.router.navigateByUrl('/agent/tickets'),
      error: err => this.show(errorText(err), true)
    });
  }

  // Everyone: POST /api/tickets/7/replies — the server takes my name and role from my token
  reply(t: Ticket) {
    this.api.addReply(t.id, this.text).subscribe({
      next: r => {
        this.replies.update(list => [...list, r]);
        this.text = '';
        this.show('Reply sent.', false);
        if (this.api.isStaff())                     // the reply also made a notification: show it
          this.api.getNotifications(t.id).subscribe(list => this.notifications.set(list));
      },
      error: err => this.show(errorText(err), true)
    });
  }

  private show(text: string, error: boolean) {
    this.message.set(text);
    this.isError.set(error);
  }
}
