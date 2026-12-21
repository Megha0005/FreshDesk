// home.ts — the PUBLIC home page (anyone, no login). Explains the helpdesk and sends people on.

import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../api.service';
import { homeFor } from '../auth.guard';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  template: `
    <section class="hero">
      <h1>How can we help you?</h1>
      <p>Raise a support ticket and our team will answer you here. Fast. Friendly. Professional support.</p>

      @if (api.user(); as u) {
        <!-- logged in: one button to "my" start page -->
        <div class="hero-actions">
          <a class="button big" [routerLink]="start(u.role)">
            {{ u.role === 'Customer' ? '📋 Go to My Tickets' : '🎫 Go to Tickets' }}
          </a>
          <a class="button big light" routerLink="/help">📚 Browse Help Center</a>
        </div>
      } @else {
        <div class="hero-actions">
          <a class="button big" routerLink="/signup">Create an account</a>
          <a class="button big light" routerLink="/login">Login</a>
        </div>
      }
    </section>

    <section class="cards">
      <div class="card feature-card">
        <h3>📝 1. Sign up</h3>
        <p>Make a free customer account with your email. It takes less than a minute.</p>
        <a routerLink="/signup" class="card-link">Get started →</a>
      </div>
      <div class="card feature-card">
        <h3>🎫 2. Raise a ticket</h3>
        <p>Tell us the problem. Add a screenshot if it helps. You'll get a ticket number to track it.</p>
        <a routerLink="/my-tickets" class="card-link">Raise a ticket →</a>
      </div>
      <div class="card feature-card">
        <h3>💬 3. Talk to us</h3>
        <p>Our agents reply on the ticket. You get an email when they do, so you won't miss it.</p>
        <a routerLink="/help" class="card-link">Learn more →</a>
      </div>
      <div class="card feature-card">
        <h3>📚 Help Center</h3>
        <p>Search our help articles first. Many answers take one minute, no ticket needed.</p>
        <a routerLink="/help" class="card-link">Browse articles →</a>
      </div>
      <div class="card feature-card">
        <h3>🔔 Notifications</h3>
        <p>See every email and SMS we sent you about your tickets. Never miss an update.</p>
        <a routerLink="/notifications" class="card-link">View all →</a>
      </div>
      <div class="card feature-card">
        <h3>📊 Reports</h3>
        <p>Our team watches reply times closely. We're committed to your satisfaction.</p>
        <a routerLink="/agent/reports" class="card-link">View reports →</a>
      </div>
    </section>
  `,
  styles: [`
    :host {
      display: block;
    }

    .hero-actions {
      display: flex;
      gap: 12px;
      flex-wrap: wrap;
      margin-top: 24px;
    }

    .feature-card {
      cursor: pointer;
      position: relative;
      display: flex;
      flex-direction: column;
    }

    .feature-card h3 {
      color: var(--brand);
      margin-bottom: 8px;
    }

    .feature-card p {
      flex: 1;
      margin: 0 0 12px;
      color: var(--text-secondary);
      line-height: 1.6;
    }

    .card-link {
      color: var(--brand);
      font-weight: 600;
      text-decoration: none;
      transition: all var(--transition);
      display: inline-flex;
      align-items: center;
      gap: 4px;
    }

    .card-link:hover {
      color: var(--brand-hover);
      text-decoration: none;
      transform: translateX(4px);
    }
  `]
})
export class HomePage {
  api = inject(ApiService);
  start = homeFor;            // Customer → /my-tickets, Agent/Admin → /agent/tickets
}
