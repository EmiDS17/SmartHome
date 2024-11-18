import { Component, Input } from '@angular/core';
import { CompanyInfoResponse } from '../../backend/services/admin/Models/company-info-response';
import { TableComponent } from "../../components/table/table.component";

@Component({
  selector: 'app-companies-table',
  standalone: true,
  imports: [TableComponent],
  templateUrl: './companies-table.component.html',
  styles: ``
})
export class CompaniesTableComponent {
  @Input({ required: true }) rows!: CompanyInfoResponse[];

  headers = [
    { label: 'Name', key: 'companyName' },
    { label: 'Owner', key: 'ownerFullName' },
    { label: 'Owner Email', key: 'ownerEmail' },
    { label: 'Rut', key: 'rut' }
  ];
}
