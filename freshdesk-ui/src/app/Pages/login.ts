// login.ts — Interactive login page with show/hide password & quick demo staff fill.
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService } from '../api.service';
import { homeFor } from '../auth.guard';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="auth-wrap">
      <form class="card auth-card" (ngSubmit)="login()">
        <div class="auth-head">
          <h2>Welcome back</h2>
          <p class="hint">Sign in to manage tickets, contacts, and reports.</p>
        </div>

        <label>Email
          <input name="email" type="email" [(ngModel)]="email" placeholder="you&#64;company.com" required />
        </label>

        <label>Password
          <div class="input-group">
            <input name="password" [type]="showPass() ? 'text' : 'password'" [(ngModel)]="password" placeholder="••••••••" required />
            <button type="button" class="icon-btn" (click)="showPass.set(!showPass())" [attr.aria-label]="showPass() ? 'Hide password' : 'Show password'">
              {{ showPass() ? 'Hide' : 'Show' }}
            </button>
          </div>
        </label>

        <button type="submit" [disabled]="loading()">
          {{ loading() ? 'Signing in…' : 'Login' }}
        </button>

        <p class="error">{{ error() }}</p>

        <div class="demo-box">
          <span class="hint">Quick fill demo staff:</span>
          <div class="row">
            <button type="button" class="small light" (click)="fill('admin@freshdesk.com', 'Admin@123')">Admin</button>
            <button type="button" class="small light" (click)="fill('agent@freshdesk.com', 'Agent@123')">Agent</button>
          </div>
        </div>

        <p class="auth-foot">New customer? <a routerLink="/signup">Create an account</a></p>
      </form>
    </div>
  `
})
export class LoginPage {
  private api = inject(ApiService);
  private router = inject(Router);
  email = '';
  password = '';
  showPass = signal(false);
  loading = signal(false);
  error = signal('');

  fill(email: string, password: string) {
    this.email = email;
    this.password = password;
    this.error.set('');
  }

  login() {
    this.loading.set(true);
    this.error.set('');
    this.api.login(this.email, this.password).subscribe({
      next: res => {
        this.loading.set(false);
        this.api.saveLogin(res);
        this.router.navigateByUrl(homeFor(res.role));
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Wrong email or password.');
      }
    });
  }
}
