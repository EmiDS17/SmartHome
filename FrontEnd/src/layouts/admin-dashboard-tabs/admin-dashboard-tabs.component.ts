import { Component } from '@angular/core';
import { TabItem } from '../../components/tabs/tab-item';
import { TabsComponent } from "../../components/tabs/tabs.component";

@Component({
  selector: 'app-admin-dashboard-tabs',
  standalone: true,
  imports: [TabsComponent],
  templateUrl: './admin-dashboard-tabs.component.html',
  styles: ``
})
export class AdminDashboardTabsComponent {
  tabItems: TabItem[] = [
    { label: 'Accounts', icon: 'groups', route: './accounts'},
    { label: 'Companies', icon: 'apartment', route: './companies' },
  ];
}
