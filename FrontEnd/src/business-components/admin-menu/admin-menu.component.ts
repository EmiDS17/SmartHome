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
    { label: 'Manage Accounts', icon: 'group', route: '/admin/management' },
    { label: 'Dashboard', icon: 'bar_chart_4_bars', route: '/admin/dashboard' },
  ];
}
