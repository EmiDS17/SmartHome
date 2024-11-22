import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CreateHomeComponent } from './create-home/create-home.component';
import { CreateHomeRoutingModule } from "./create-home-routing.module";
import { HomeFormComponent } from './create-home/home-form/home-form.component';
import { FormComponent } from "../../../components/form-elements/form/form.component";
import { FormInputComponent } from "../../../components/form-elements/form-input/form-input.component";
import { FormButtonComponent } from "../../../components/form-elements/form-button/form-button.component";
import { ButtonComponent } from "../../../components/button/button.component";
import { ErrorModalComponent } from "../../../components/error-modal/error-modal.component";
import { SuccessModalComponent } from "../../../components/success-modal/success-modal.component";


@NgModule({
  declarations: [
    CreateHomeComponent,
    HomeFormComponent
  ],
  imports: [
    CommonModule,
    CreateHomeRoutingModule,
    FormComponent,
    FormInputComponent,
    FormButtonComponent,
    ButtonComponent,
    ErrorModalComponent,
    SuccessModalComponent
]
})
export class CreateHomeModule {
}
