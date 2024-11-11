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
  adminItems = ['Dashboard', 'Users', 'Settings'];
}
