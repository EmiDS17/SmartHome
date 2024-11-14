import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ViewAccountsPageComponent } from './view-accounts-page/view-accounts-page.component';
import { AccountsTableComponent } from "../../../business-components/accounts-table/accounts-table.component";
import { DashboardRoutingModule } from './dashboard-routing.module';



@NgModule({
  declarations: [ViewAccountsPageComponent],
  imports: [
    CommonModule,
    DashboardRoutingModule,
    AccountsTableComponent
]
})
export class DashboardModule { }
