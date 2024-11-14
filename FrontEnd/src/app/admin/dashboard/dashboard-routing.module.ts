import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ViewAccountsPageComponent } from './view-accounts-page/view-accounts-page.component';

const routes: Routes = [
  {
    path: 'viewAccounts',
    component: ViewAccountsPageComponent
  }
];



@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DashboardRoutingModule { }
