import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { CreateCompanyPageComponent } from './create-company/create-company-page/create-company-page.component';
import { RegisterDevicePageComponent } from './register-device/register-device-page/register-device-page.component';
import {ImportDeviceComponent} from "./import-device/import-device.component";

const routes: Routes = [
  {
    path: 'createCompany',
    component: CreateCompanyPageComponent
  },
  {
    path: 'registerDevice',
    component: RegisterDevicePageComponent
  },
  {
    path: 'importDevice',
    component: ImportDeviceComponent
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CompanyOwnerRoutingModule { }
