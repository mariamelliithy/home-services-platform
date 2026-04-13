import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { UserRole } from '@shared/models/models';

// Blocks unauthenticated users — redirects to /auth/login
export const authGuard: CanActivateFn = () => {
  const auth   = inject(AuthService);
  const router = inject(Router);

  if (auth.isLoggedIn()) return true;

  router.navigate(['/auth/login']);
  return false;
};

// Blocks users who don't have the required role
export const roleGuard = (role: UserRole): CanActivateFn => () => {
  const auth   = inject(AuthService);
  const router = inject(Router);

  if (auth.currentUser()?.role === role) return true;

  router.navigate(['/']);
  return false;
};

// Blocks already-logged-in users from visiting /auth pages
export const guestGuard: CanActivateFn = () => {
  const auth   = inject(AuthService);
  const router = inject(Router);

  if (!auth.isLoggedIn()) return true;

  router.navigate(['/']);
  return false;
};
