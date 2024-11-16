import { CanActivateFn } from '@angular/router';

export const companyOwnerGuard: CanActivateFn = (route, state) => {
  const isNotCompanyOwner = !localStorage.getItem('role')?.includes('CompanyOwner');

  if (isNotCompanyOwner) {
    return false;
  }

  return true;
};
