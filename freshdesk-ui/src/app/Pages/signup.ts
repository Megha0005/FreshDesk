// signup.ts — Interactive customer registration page.
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, errorText } from '../api.service';

@Component({
  selector: 'app-signup',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="auth-wrap">
      <form class="card auth-card" (ngSubmit)="signup()">
        <div class="auth-head">
          <h2>Create an account</h2>
          <p class="hint">Raise tickets and track replies in one place.</p>
        </div>

        <label>Full name
          <input name="name" [(ngModel)]="form.name" placeholder="Megha Kirpan" required />
        </label>

        <label>Email
          <input name="email" [(ngModel)]="form.email" type="email" placeholder="you&#64;company.com" required />
        </label>

        <label>Password (min. 6 characters)
          <div class="input-group">
            <input name="password" [type]="showPass() ? 'text' : 'password'" [(ngModel)]="form.password" minlength="6" required />
            <button type="button" class="icon-btn" (click)="showPass.set(!showPass())">
              {{ showPass() ? 'Hide' : 'Show' }}
            </button>
          </div>
        </label>

        <div class="two-cols compact">
          <label>Phone <input name="phone" [(ngModel)]="form.phone" placeholder="+91…" /></label>
          <label>Company <input name="company" [(ngModel)]="form.company" placeholder="Optional" /></label>
        </div>

        <button type="submit" [disabled]="loading()">
          {{ loading() ? 'Creating account…' : 'Sign up' }}
        </button>

        <p class="error">{{ error() }}</p>
        <p class="auth-foot">Already have an account? <a routerLink="/login">Login</a></p>
      </form>
    </div>
  `
})
export class SignupPage {
  private api = inject(ApiService);
  private router = inject(Router);
  form = { name: '', email: '', password: '', phone: '', company: '' };
  showPass = signal(false);
  loading = signal(false);
  error = signal('');

  signup() {
    this.loading.set(true);
    this.error.set('');
    this.api.signup(this.form).subscribe({
      next: res => {
        this.loading.set(false);
        this.api.saveLogin(res);
        this.router.navigateByUrl('/my-tickets');
      },
      error: err => {
        this.loading.set(false);
        this.error.set(errorText(err));
      }
    });
  }
}
