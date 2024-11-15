import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ViewAccountsPageComponent } from './view-accounts-page/view-accounts-page.component';
import { AdminDashboardTabsComponent } from '../../../layouts/admin-dashboard-tabs/admin-dashboard-tabs.component';

const routes: Routes = [
  {
    path: '',
    component: AdminDashboardTabsComponent,
    children: [
      {
        path: 'accounts',
        component: ViewAccountsPageComponent
      }
    ]
  }];



@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DashboardRoutingModule { }
