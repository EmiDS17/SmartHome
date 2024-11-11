import { Component } from '@angular/core';
import { MenuComponent } from '../../components/menu/menu.component';

@Component({
  selector: 'app-company-owner-menu',
  standalone: true,
  imports: [MenuComponent],
  templateUrl: './company-owner-menu.component.html',
  styles: ``,
})
export class CompanyOwnerMenuComponent {
  companyOwnerItems = ['Dashboard', 'Employees', 'Settings'];
}
