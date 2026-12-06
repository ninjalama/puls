import { HttpInterceptorFn } from '@angular/common/http';

// Bff-en godtar bare kall til /api og /bff som har denne headeren
export const csrfInterceptor: HttpInterceptorFn = (req, next) => {
  if (req.url.startsWith('/api') || req.url.startsWith('/bff')) {
    req = req.clone({ setHeaders: { 'X-CSRF': '1'} })
  }

  return next(req);
};
