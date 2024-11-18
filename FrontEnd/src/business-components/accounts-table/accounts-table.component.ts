import { Component, Input } from '@angular/core';
import { TableComponent } from "../../components/table/table.component";
import { AccountInfoResponse } from '../../backend/services/admin/Models/account-info-response';

@Component({
  selector: 'app-accounts-table',
  standalone: true,
  imports: [TableComponent],
  templateUrl: './accounts-table.component.html',
  styles: ``
})
export class AccountsTableComponent {
  @Input({ required: true }) rows!: AccountInfoResponse[];

  headers = [
    { label: 'First Name', key: 'firstName' },
    { label: 'Last Name', key: 'lastName' },
    { label: 'Full Name', key: 'fullName' },
    { label: 'Role', key: 'role' },
    { label: 'Created On', key: 'createdOn' }
  ];
}
