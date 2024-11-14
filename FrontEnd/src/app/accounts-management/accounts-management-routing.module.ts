import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { RegisterAdminPageComponent } from './register-admin/register-admin-page/register-admin-page.component';

const routes: Routes = [
  {
    path: 'registerAdmin',
    component: RegisterAdminPageComponent
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AccountsManagementRoutingModule { }
