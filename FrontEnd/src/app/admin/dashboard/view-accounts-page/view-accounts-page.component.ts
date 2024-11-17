import { Component } from '@angular/core';
import { UserInfo } from '../../../../backend/services/models/user-info';

@Component({
  selector: 'app-view-accounts-page',
  templateUrl: './view-accounts-page.component.html',
  styleUrls: ['./view-accounts-page.component.css']
})
export class ViewAccountsPageComponent {

    currentAccounts: UserInfo[] = [];

    accounts: UserInfo[] = [
      { firstName: 'Emi', lastName: 'Dos Santos', fullName: 'Emi Dos Santos', Role: 'Company Owner', createdAt: '2023-06-25' },
      { firstName: 'Seba', lastName: 'Medrano', fullName: 'Seba Medrano', Role: 'Home Owner', createdAt: '2024-07-11' },
      { firstName: 'John', lastName: 'Doe', fullName: 'John Doe', Role: 'Admin', createdAt: '2021-01-01' },
      { firstName: 'Emi', lastName: 'Dos Santos', fullName: 'Emi Dos Santos', Role: 'Company Owner', createdAt: '2023-06-25' },
      { firstName: 'Seba', lastName: 'Medrano', fullName: 'Seba Medrano', Role: 'Home Owner', createdAt: '2024-07-11' },
      { firstName: 'John', lastName: 'Doe', fullName: 'John Doe', Role: 'Admin', createdAt: '2021-01-01' },
      { firstName: 'Emi', lastName: 'Dos Santos', fullName: 'Emi Dos Santos', Role: 'Company Owner', createdAt: '2023-06-25' },
      { firstName: 'Seba', lastName: 'Medrano', fullName: 'Seba Medrano', Role: 'Home Owner', createdAt: '2024-07-11' },
      { firstName: 'John', lastName: 'Doe', fullName: 'John Doe', Role: 'Admin', createdAt: '2021-01-01' },
      { firstName: 'Emi', lastName: 'Dos Santos', fullName: 'Emi Dos Santos', Role: 'Company Owner', createdAt: '2023-06-25' },
      { firstName: 'Seba', lastName: 'Medrano', fullName: 'Seba Medrano', Role: 'Home Owner', createdAt: '2024-07-11' },
      { firstName: 'John', lastName: 'Doe', fullName: 'John Doe', Role: 'Admin', createdAt: '2021-01-01' },
  ];

    secondAccounts: UserInfo[] = [
      { firstName: 'Manuel', lastName: 'Grana', fullName: 'Manuel Grana', Role: 'Company Owner', createdAt: '2023-06-25' },
      { firstName: 'Nico', lastName: 'Santoro', fullName: 'Nico Santoro', Role: 'Home Owner', createdAt: '2024-07-11' },
      { firstName: 'John', lastName: 'Doe', fullName: 'John Doe', Role: 'Admin', createdAt: '2021-01-01' },
    ];

  totalPages = 4;

  constructor() {
    this.currentAccounts = this.accounts;
  }

  public onPageChange(page: number) {
    if (page % 2 == 1) {
      this.currentAccounts = this.accounts;
    } else {
      this.currentAccounts = this.secondAccounts;
    }

    console.log('Page changed to: ', page);
  }

}
