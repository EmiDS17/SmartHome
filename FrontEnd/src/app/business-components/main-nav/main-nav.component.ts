import { Component } from '@angular/core';

@Component({
  selector: 'app-main-nav',
  templateUrl: './main-nav.component.html',
  styleUrl: './main-nav.component.css'
})
export class MainNavComponent {

  adminItems = ['Dashboard', 'Users', 'Settings'];
  homeOwnerItems = ['Dashboard', 'Profile', 'Settings'];
  companyOwnerItems = ['Dashboard', 'Employees', 'Settings'];

  menuButtonClass: string = 'active small-round';

  showMenu: boolean = false;

  toggleMenu() {
    this.showMenu = !this.showMenu;
  }
}
