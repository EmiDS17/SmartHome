import { Component } from '@angular/core';
import { UserInfo } from '../../../../backend/services/models/user-info';

@Component({
  selector: 'app-view-accounts-page',
  templateUrl: './view-accounts-page.component.html',
  styles: `article { height: 92vh; max-height: 100vh; }
  h1 { margin-bottom: 0.5rem; padding-bottom: 0.5rem; }
  div { width: 100%; max-width: 170vh;  height: 100%; }`
})
export class ViewAccountsPageComponent {

    accounts: UserInfo[] = [
      { firstName: 'Emi', lastName: 'Dos Santos', fullName: 'Emi Dos Santos', Role: 'Company Owner', createdAt: '2023-06-25' },
      { firstName: 'Seba', lastName: 'Medrano', fullName: 'Seba Medrano', Role: 'Home Owner', createdAt: '2024-07-11' },
      { firstName: 'John', lastName: 'Doe', fullName: 'John Doe', Role: 'Admin', createdAt: '2021-01-01' },
  ];

}
