import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { ApiService } from './api.service';

export function roleGuard(...roles: string[]): CanActivateFn {
  return () => {
    const api = inject(ApiService);
    const router = inject(Router);
    if (!api.user()) return router.parseUrl('/login');
    if (roles.includes(api.role())) return true;
    return router.parseUrl('/');
  };
}

export function homeFor(role: string): string {
  return role === 'Customer' ? '/my-tickets' : '/agent/tickets';
}
