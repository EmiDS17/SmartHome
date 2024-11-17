import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RegisterAdminFormComponent } from './register-admin/register-admin-form/register-admin-form.component';
import { RegisterOthersFormComponent } from '../../../business-components/register-others-form/register-others-form.component';
import { RegisterAdminPageComponent } from './register-admin/register-admin-page/register-admin-page.component';
import { AccountsManagementRoutingModule } from './accounts-management-routing.module';
import { RegisterCompanyOwnerFormComponent } from './register-company-owner/register-company-owner-form/register-company-owner-form.component';
import { RegisterCompanyOwnerPageComponent } from './register-company-owner/register-company-owner-page/register-company-owner-page.component';
import { SuccessModalComponent } from "../../../components/success-modal/success-modal.component";
import { ErrorModalComponent } from "../../../components/error-modal/error-modal.component";

@NgModule({
  declarations: [RegisterAdminFormComponent, RegisterAdminPageComponent,
    RegisterCompanyOwnerFormComponent, RegisterCompanyOwnerPageComponent],
  imports: [
    CommonModule,
    AccountsManagementRoutingModule,
    RegisterOthersFormComponent,
    SuccessModalComponent,
    ErrorModalComponent
]
})
export class AccountsManagementModule { }
