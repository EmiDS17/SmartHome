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
import { RegisterWindowSensorFormComponent } from './register-device/register-device-forms/register-window-sensor-form/register-window-sensor-form.component';
import { ReactiveFormsModule } from '@angular/forms';
import { RegisterDevicePageComponent } from './register-device/register-device-page/register-device-page.component';
import { DropdownComponent } from "../../components/dropdown/dropdown.component";
import { RegisterCameraFormComponent } from './register-device/register-device-forms/register-camera-form/register-camera-form.component';
import { FormCheckboxComponent } from "../../components/form-elements/form-checkbox/form-checkbox.component";
import { RegisterLampFormComponent } from './register-device/register-device-forms/register-lamp-form/register-lamp-form.component';
import { RegisterMovementSensorFormComponent } from './register-device/register-device-forms/register-movement-sensor-form/register-movement-sensor-form.component';
import { ImportDeviceComponent } from './import-device/import-device.component';



@NgModule({
  declarations: [
    CreateCompanyFormComponent,
    CreateCompanyPageComponent,
    RegisterWindowSensorFormComponent,
    RegisterDevicePageComponent,
    RegisterCameraFormComponent,
    RegisterLampFormComponent,
    RegisterMovementSensorFormComponent,
    ImportDeviceComponent
  ],
  imports: [
    CommonModule,
    CompanyOwnerRoutingModule,
    FormComponent,
    FormInputComponent,
    FormDropdownComponent,
    FormButtonComponent,
    ErrorModalComponent,
    SuccessModalComponent,
    ReactiveFormsModule,
    DropdownComponent,
    FormCheckboxComponent
]
})
export class CompanyOwnerModule { }
