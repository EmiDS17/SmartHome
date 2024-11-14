import { Component } from '@angular/core';
import { MenuComponent } from '../../components/menu/menu.component';

@Component({
  selector: 'app-admin-menu',
  standalone: true,
  imports: [MenuComponent],
  templateUrl: './admin-menu.component.html',
  styles: ``,
})
export class AdminMenuComponent {
  adminItems = [
    { label: 'Register Company Owner Account', route: '/admin/management/registerCompanyOwner' },
    { label: 'Register Admin Account', route: '/admin/management/registerAdmin' },
    { label: 'Delete Admin Account', route: '/admin/management/deleteAdmin' },
    { label: 'View Accounts', route: '/admin/dashboard/viewAccounts' },
    { label: 'View Companies', route: '/admin/dashboard/viewCompanies' },
  ];
}
