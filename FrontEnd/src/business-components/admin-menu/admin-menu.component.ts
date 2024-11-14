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
    { label: 'Register Company Owner Account', route: '/admin/registerCompanyOwner' },
    { label: 'Register Admin Account', route: '/admin/registerAdmin' },
    { label: 'Delete Admin Account', route: '/admin/deleteAdmin' },
    { label: 'View All Accounts', route: '/admin/allAccounts' },
    { label: 'View All Companies', route: '/admin/allCompanies' },
  ];
}
