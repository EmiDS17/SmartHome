import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminDashboardTabsComponent } from '../../../layouts/admin-dashboard-tabs/admin-dashboard-tabs.component';
import { ViewAccountsPageComponent } from './view-accounts-page/view-accounts-page.component';
import { ViewCompaniesPageComponent } from './view-companies-page/view-companies-page.component';

const routes: Routes = [
  {
    path: '',
    component: AdminDashboardTabsComponent,
    children: [
      {
        path: 'accounts',
        component: ViewAccountsPageComponent
      },
      {
        path: 'companies',
        component: ViewCompaniesPageComponent
      }
    ]
  }];



@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DashboardRoutingModule { }
