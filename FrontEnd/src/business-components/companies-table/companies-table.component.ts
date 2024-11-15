import { Component, Input } from '@angular/core';
import { CompanyInfo } from '../../backend/services/models/company-info';
import { TableComponent } from "../../components/table/table.component";

@Component({
  selector: 'app-companies-table',
  standalone: true,
  imports: [TableComponent],
  templateUrl: './companies-table.component.html',
  styles: ``
})
export class CompaniesTableComponent {
  @Input({ required: true }) rows!: CompanyInfo[];

  headers = [
    { label: 'Name', key: 'name' },
    { label: 'Owner', key: 'owner' },
    { label: 'Owner Email', key: 'ownerEmail' },
    { label: 'Rut', key: 'rut' }
  ];
}
