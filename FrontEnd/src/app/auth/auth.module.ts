import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { LoginFormComponent } from './login-form/login-form.component';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { FormButtonComponent } from '../../components/form-elements/form-button/form-button.component';
import { FormCheckboxComponent } from "../../components/form-elements/form-checkbox/form-checkbox.component";
import { AuthRoutingModule } from './auth-routing.module';
import { LoginPageComponent } from './login-page/login-page.component';
import { ErrorModalComponent } from "../../components/error-modal/error-modal.component";



@NgModule({
  declarations: [LoginFormComponent, LoginPageComponent],
  imports: [
    CommonModule,
    AuthRoutingModule,
    FormComponent,
    FormInputComponent,
    FormButtonComponent,
    FormCheckboxComponent,
    ErrorModalComponent
]
})
export class AuthModule { }
