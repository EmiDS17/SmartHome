import { Component, Input } from '@angular/core';
import { TableComponent } from "../../components/table/table.component";
import { UserInfo } from '../../backend/services/models/user-info';

@Component({
  selector: 'app-accounts-table',
  standalone: true,
  imports: [TableComponent],
  templateUrl: './accounts-table.component.html',
  styles: ``
})
export class AccountsTableComponent {
  @Input({ required: true }) rows!: UserInfo[];

  headers = [
    { label: 'First Name', key: 'firstName' },
    { label: 'Last Name', key: 'lastName' },
    { label: 'Full Name', key: 'fullName' },
    { label: 'Role', key: 'Role' },
    { label: 'Created At', key: 'createdAt' }
  ];
}
