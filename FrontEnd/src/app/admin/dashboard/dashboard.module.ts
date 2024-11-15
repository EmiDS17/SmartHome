import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ViewAccountsPageComponent } from './view-accounts-page/view-accounts-page.component';
import { AccountsTableComponent } from "../../../business-components/accounts-table/accounts-table.component";
import { DashboardRoutingModule } from './dashboard-routing.module';
import { TablePaginationComponent } from "../../../components/table-pagination/table-pagination.component";



@NgModule({
  declarations: [ViewAccountsPageComponent],
  imports: [
    CommonModule,
    DashboardRoutingModule,
    AccountsTableComponent,
    TablePaginationComponent,
]
})
export class DashboardModule { }
