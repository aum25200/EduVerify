
import { inject } from '@angular/core';
import {
  CanActivateFn,
  Router
} from '@angular/router';
import { AuthService } from '../services/auth';
import { map, catchError, of } from 'rxjs';

export const roleGuard: CanActivateFn = (route) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  const token = sessionStorage.getItem('token');

  if (!token) {
    return router.createUrlTree(['/login']);
  }

  const allowedRoles: string[] = route.data['roles'] ?? [];

  return authService.getCurrentUser().pipe(
    map((response) => {
      const user = response.data ?? response;
      const userRoles: string[] = user.roles ?? [];

      const hasAccess = userRoles.some(
        role => allowedRoles.includes(role)
      );

      if (hasAccess) {
        return true;
      }

      if (userRoles.includes('Student')) {
        return router.createUrlTree(['/student-dashboard']);
      }

      if (userRoles.includes('Recruiter')) {
        return router.createUrlTree(['/recruiter-dashboard']);
      }

      if (
        userRoles.includes('CollegeAdmin') ||
        userRoles.includes('AICTEAdmin')
      ) {
        return router.createUrlTree(['/admin-dashboard']);
      }

      sessionStorage.removeItem('token');
      return router.createUrlTree(['/login']);
    }),

    catchError(() => {
      sessionStorage.removeItem('token');
      return of(router.createUrlTree(['/login']));
    })
  );
};
