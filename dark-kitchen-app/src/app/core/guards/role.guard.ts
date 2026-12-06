import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../../features/auth/services/auth.service';

export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const allowedRoles: string[] = route.data['roles'];
  const userRole = authService.userRole();

  if (allowedRoles.includes(userRole)) {
    return true;
  }

  router.navigate(['/forbidden']);
  return false;
};
