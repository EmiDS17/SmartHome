import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RegisterAdminFormComponent } from './register-admin/register-admin-form/register-admin-form.component';
import { RegisterOthersFormComponent } from '../../business-components/register-others-form/register-others-form.component';
import { RegisterAdminPageComponent } from './register-admin/register-admin-page/register-admin-page.component';
import { AccountsManagementRoutingModule } from './accounts-management-routing.module';



@NgModule({
  declarations: [RegisterAdminFormComponent, RegisterAdminPageComponent],
  imports: [
    CommonModule,
    AccountsManagementRoutingModule,
    RegisterOthersFormComponent
  ]
})
export class AccountsManagementModule { }
