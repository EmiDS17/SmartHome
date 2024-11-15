import { Component } from '@angular/core';
import { CompanyInfo } from '../../../../backend/services/models/company-info';

@Component({
  selector: 'app-view-companies-page',
  templateUrl: './view-companies-page.component.html',
  styleUrl: './view-companies-page.component.css'
})
export class ViewCompaniesPageComponent {

  currentCompanies: CompanyInfo[] = [];

  companies = [
    { name: 'Company 1', owner: 'Emiliano Dos Santos', ownerEmail: 'emi@gmail.com', rut: '12234435' },
    { name: 'Company 2', owner: 'Sebastian Medrano', ownerEmail: 'seba@gmail.com', rut: '765432343' },
    { name: 'Company 3', owner: 'Juan Perez', ownerEmail: 'juanp@gmail.com', rut: '123456789' }
  ]

  secondCompanies = [
    { name: 'Company 4', owner: 'Emiliano Dos Santos', ownerEmail: 'emi2@email.com', rut: '98765456' },
    { name: 'Company 5', owner: 'Manuel Grana', ownerEmail: 'manug@email.com', rut: '1567656456' },
    { name: 'Company 6', owner: 'Nicolas Santoro', ownerEmail: 'nico@gmail.com', rut: '19846877' }
  ]

  totalPages = 4;

  constructor() {
    this.currentCompanies = this.companies;
  }

  public onPageChange(page: number) {
    if (page % 2 == 1) {
      this.currentCompanies = this.companies;
    } else {
      this.currentCompanies = this.secondCompanies;
    }

    console.log('Page changed to: ', page);
  }
}
