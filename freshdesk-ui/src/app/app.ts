// app.ts — the app's frame: the top menu stays here once, and pages change below it.

import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ApiService } from './api.service';

@Component({
  selector: 'app-root',                                  // draws inside <app-root> in index.html
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html'
})
export class App {
  api = inject(ApiService);                              // public, because app.html reads api.role()
  private router = inject(Router);

  // Logout button: forget the token, then go to the home page.
  logout() {
    this.api.logout();
    this.router.navigate(['/']);
  }
}
