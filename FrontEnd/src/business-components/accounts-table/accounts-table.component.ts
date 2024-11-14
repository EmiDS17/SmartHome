import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-accounts-table',
  standalone: true,
  imports: [],
  templateUrl: './accounts-table.component.html',
  styles: ``
})
export class AccountsTableComponent {
@Input() rows: any[] = [];

  headers = ['First Name', 'Last Name',
     'Full Name', 'Role', 'Created At'];

}
