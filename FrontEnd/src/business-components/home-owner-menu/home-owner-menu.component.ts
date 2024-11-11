import { Component } from '@angular/core';
import { MenuComponent } from '../../components/menu/menu.component';

@Component({
  selector: 'app-home-owner-menu',
  standalone: true,
  imports: [MenuComponent],
  templateUrl: './home-owner-menu.component.html',
  styleUrl: './home-owner-menu.component.css'
})
export class HomeOwnerMenuComponent {
  homeOwnerItems = ['Dashboard', 'Profile', 'Settings'];
}
