import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ViewAccountsPageComponent } from './view-accounts-page/view-accounts-page.component';
import { AccountsTableComponent } from "../../../business-components/accounts-table/accounts-table.component";
import { DashboardRoutingModule } from './dashboard-routing.module';
import { TablePaginationComponent } from "../../../components/table-pagination/table-pagination.component";
import { ViewCompaniesPageComponent } from './view-companies-page/view-companies-page.component';
import { CompaniesTableComponent } from '../../../business-components/companies-table/companies-table.component';



@NgModule({
  declarations: [ViewAccountsPageComponent, ViewCompaniesPageComponent],
  imports: [
    CommonModule,
    DashboardRoutingModule,
    AccountsTableComponent,
    TablePaginationComponent,
    CompaniesTableComponent
]
})
export class DashboardModule { }
