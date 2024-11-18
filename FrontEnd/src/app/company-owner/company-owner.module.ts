import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CreateCompanyFormComponent } from './create-company/create-company-form/create-company-form.component';
import { FormComponent } from "../../components/form-elements/form/form.component";
import { FormInputComponent } from "../../components/form-elements/form-input/form-input.component";
import { FormDropdownComponent } from "../../components/form-elements/form-dropdown/form-dropdown.component";
import { FormButtonComponent } from "../../components/form-elements/form-button/form-button.component";
import { CreateCompanyPageComponent } from './create-company/create-company-page/create-company-page.component';
import { CompanyOwnerRoutingModule } from './company-owner-routing.module';
import { ErrorModalComponent } from "../../components/error-modal/error-modal.component";
import { SuccessModalComponent } from "../../components/success-modal/success-modal.component";



@NgModule({
  declarations: [
    CreateCompanyFormComponent,
    CreateCompanyPageComponent
  ],
  imports: [
    CommonModule,
    CompanyOwnerRoutingModule,
    FormComponent,
    FormInputComponent,
    FormDropdownComponent,
    FormButtonComponent,
    ErrorModalComponent,
    SuccessModalComponent
]
})
export class CompanyOwnerModule { }
