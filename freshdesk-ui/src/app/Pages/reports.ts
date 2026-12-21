// reports.ts — AGENT/ADMIN area: numbers about the helpdesk (counts, reply time, work per agent).
// Calls: GET /api/reports/summary   (Reports.Api reads tickets + replies from Tickets.Api and adds them up)
// The bars are plain HTML + CSS (no chart library), so the code stays short.

import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ApiService, Report, errorText } from '../api.service';

@Component({
  selector: 'app-reports',
  imports: [DatePipe],
  template: `
    <div class="title-row">
      <h2>Reports</h2>
      <button class="light" (click)="load()">↻ Refresh</button>
    </div>
    <p class="error">{{ error() }}</p>

    @if (report(); as r) {
      <!-- the four big numbers -->
      <div class="kpis">
        <div class="kpi blue"><b>{{ r.total }}</b><span>Tickets in total</span></div>
        <div class="kpi green"><b>{{ r.open }}</b><span>Open now</span></div>
        <div class="kpi orange"><b>{{ r.unanswered }}</b><span>Waiting for a first reply</span></div>
        <div class="kpi purple"><b>{{ minutes(r.avgFirstReplyMinutes) }}</b><span>Average first reply time</span></div>
      </div>

      <div class="two-cols">
        <div class="card">
          <h3>Tickets by status</h3>
          @for (s of r.byStatus; track s.name) {
            <div class="bar-row">
              <span class="bar-label">{{ s.name }}</span>
              <div class="bar-track"><div class="bar-fill {{ s.name }}" [style.width.%]="pct(s.value, r.byStatus)"></div></div>
              <span class="bar-value">{{ s.value }}</span>
            </div>
          }
        </div>
        <div class="card">
          <h3>Tickets by priority</h3>
          @for (p of r.byPriority; track p.name) {
            <div class="bar-row">
              <span class="bar-label">{{ p.name }}</span>
              <div class="bar-track"><div class="bar-fill P{{ p.name }}" [style.width.%]="pct(p.value, r.byPriority)"></div></div>
              <span class="bar-value">{{ p.value }}</span>
            </div>
          }
        </div>
      </div>

      <div class="card">
        <h3>New tickets, last 7 days</h3>
        <div class="cols">
          @for (d of r.last7Days; track d.day) {
            <div class="col">
              <span class="col-value">{{ d.created }}</span>
              <div class="col-bar" [style.height.px]="colHeight(d.created, r)"></div>
              <small>{{ d.day | date: 'EEE d' }}</small>
            </div>
          }
        </div>
      </div>

      <div class="card">
        <h3>Work per agent</h3>
        <table>
          <tr><th>Agent</th><th>Replies written</th><th>Tickets answered</th><th></th></tr>
          @for (a of r.agents; track a.name) {
            <tr>
              <td><b>{{ a.name }}</b></td>
              <td>{{ a.replies }}</td>
              <td>{{ a.tickets }}</td>
              <td class="wide"><div class="bar-track"><div class="bar-fill Open" [style.width.%]="agentPct(a.replies, r)"></div></div></td>
            </tr>
          } @empty {
            <tr><td colspan="4">No agent replies yet.</td></tr>
          }
        </table>
      </div>
    }
  `
})
export class ReportsPage {
  private api = inject(ApiService);
  report = signal<Report | null>(null);
  error = signal('');

  constructor() { this.load(); }

  load() {
    this.api.getReport().subscribe({
      next: r => { this.report.set(r); this.error.set(''); },
      error: err => this.error.set(errorText(err))     // 503 when Tickets.Api is down
    });
  }

  // 135 → "2 h 15 min"
  minutes(m: number) {
    if (!m) return '–';
    if (m < 60) return `${Math.round(m)} min`;
    if (m < 1440) return `${Math.floor(m / 60)} h ${Math.round(m % 60)} min`;
    return `${(m / 1440).toFixed(1)} days`;
  }

  // Bar width in percent: the biggest value fills the bar.
  pct(value: number, list: { value: number }[]) {
    const max = Math.max(...list.map(x => x.value), 1);
    return (value / max) * 100;
  }

  agentPct(replies: number, r: Report) {
    return (replies / Math.max(...r.agents.map(a => a.replies), 1)) * 100;
  }

  colHeight(value: number, r: Report) {
    return 6 + (value / Math.max(...r.last7Days.map(d => d.created), 1)) * 110;
  }
}
