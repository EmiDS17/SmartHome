import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { CreateCompanyPageComponent } from './create-company/create-company-page/create-company-page.component';

const routes: Routes = [
  {
    path: 'createCompany',
    component: CreateCompanyPageComponent
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CompanyOwnerRoutingModule { }
