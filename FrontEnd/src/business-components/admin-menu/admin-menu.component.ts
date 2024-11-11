import { Component } from '@angular/core';
import { MenuComponent } from '../../components/menu/menu.component';

@Component({
  selector: 'app-admin-menu',
  standalone: true,
  imports: [MenuComponent],
  templateUrl: './admin-menu.component.html',
  styleUrl: './admin-menu.component.css'
})
export class AdminMenuComponent {
  adminItems = ['Dashboard', 'Users', 'Settings'];
}
