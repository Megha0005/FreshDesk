// auth.interceptor.ts — adds the login token to EVERY API call, so no page has to remember it.

import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = localStorage.getItem('token');
  if (!token) return next(req);

  const withToken = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  return next(withToken);
};
