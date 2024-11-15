import { Component } from '@angular/core';
import { TabItem } from '../../components/tabs/tab-item';
import { TabsComponent } from "../../components/tabs/tabs.component";

@Component({
  selector: 'app-admin-management-tabs',
  standalone: true,
  imports: [TabsComponent],
  templateUrl: './admin-management-tabs.component.html',
  styles: ``
})
export class AdminManagementTabsComponent {
  tabItems: TabItem[] = [
    { label: 'Register Company Owner', icon: 'person_add', route: './registerCompanyOwner'},
    { label: 'Register Admin', icon: 'add_moderator', route: './registerAdmin' },
    { label: 'Delete Admin', icon: 'remove_moderator', route: './deleteAdmin' },
  ];
}
