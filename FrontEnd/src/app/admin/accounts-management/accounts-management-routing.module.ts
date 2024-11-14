import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { RegisterAdminPageComponent } from './register-admin/register-admin-page/register-admin-page.component';
import { RegisterCompanyOwnerPageComponent } from './register-company-owner/register-company-owner-page/register-company-owner-page.component';

const routes: Routes = [
  {
    path: 'registerAdmin',
    component: RegisterAdminPageComponent
  },
  {
    path: 'registerCompanyOwner',
    component: RegisterCompanyOwnerPageComponent
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AccountsManagementRoutingModule { }
