import { Component } from '@angular/core';
import { MenuComponent } from '../../components/menu/menu.component';

@Component({
  selector: 'app-home-owner-menu',
  standalone: true,
  imports: [MenuComponent],
  templateUrl: './home-owner-menu.component.html',
  styles: ``,
})
export class HomeOwnerMenuComponent {
  homeOwnerItems = [
    { label: 'Create Home', route: '/homeOwner/createHome' },
    { label: 'Manage Homes', route: '/homeOwner/manageHomes' },
  ];
}
