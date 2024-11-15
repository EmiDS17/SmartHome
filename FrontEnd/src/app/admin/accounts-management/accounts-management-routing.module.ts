import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { RegisterAdminPageComponent } from './register-admin/register-admin-page/register-admin-page.component';
import { RegisterCompanyOwnerPageComponent } from './register-company-owner/register-company-owner-page/register-company-owner-page.component';
import { AdminManagementTabsComponent } from '../../../layouts/admin-management-tabs/admin-management-tabs.component';

const routes: Routes = [
  {
    path: '',
    component: AdminManagementTabsComponent,
    children: [
      {
        path: 'registerAdmin',
        component: RegisterAdminPageComponent
      },
      {
        path: 'registerCompanyOwner',
        component: RegisterCompanyOwnerPageComponent
      }
    ]
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AccountsManagementRoutingModule { }
