import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RegisterFormComponent } from './register-form/register-form.component';
import { RegisterPageComponent } from './register-page/register-page.component';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { FormButtonComponent } from '../../components/form-elements/form-button/form-button.component';
import { RegisterRoutingModule } from './register-routing.module';
import { ErrorModalComponent } from "../../components/error-modal/error-modal.component";



@NgModule({
  declarations: [RegisterFormComponent, RegisterPageComponent],
  imports: [
    CommonModule,
    RegisterRoutingModule,
    FormComponent,
    FormInputComponent,
    FormButtonComponent,
    ErrorModalComponent
]
})
export class RegisterModule { }
