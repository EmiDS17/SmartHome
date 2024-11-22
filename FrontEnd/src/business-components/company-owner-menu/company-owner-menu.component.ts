import { Component } from '@angular/core';
import { MenuComponent } from '../../components/menu/menu.component';
import { MenuItem } from '../../components/menu/menu-item';

@Component({
  selector: 'app-company-owner-menu',
  standalone: true,
  imports: [MenuComponent],
  templateUrl: './company-owner-menu.component.html',
  styles: ``,
})
export class CompanyOwnerMenuComponent {
  companyOwnerItems: MenuItem[] = [
    { label: 'Create Company', icon: "apartment" , route: '/companyOwner/createCompany' },
    { label: 'Register Devices', icon: "contract_edit" , route: '/companyOwner/registerDevice' },
    { label: 'ImportDevices', icon: "contract_edit" , route: '/companyOwner/importDevice' },
  ];
}
