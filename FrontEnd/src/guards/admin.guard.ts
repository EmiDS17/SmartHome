import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

export const adminGuard: CanActivateFn = (route, state) => {
  const isNotAdmin = !localStorage.getItem('role')?.includes('Admin');

  if (isNotAdmin) {
    const router = inject(Router);

    return router.parseUrl('');
  }

  return true;
};
