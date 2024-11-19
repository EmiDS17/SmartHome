import { Injectable } from '@angular/core';
import { AdminDashboardApiRepositoryService } from '../../repositories/admin-dashboard-api-repository.service';
import { GetAccountsQueryParams } from './Models/get-accounts-query-params';
import { Observable } from 'rxjs';
import { GetAccountsResponse } from './Models/get-accounts-response';
import { GetCompaniesResponse } from './Models/get-companies-response';
import { GetCompaniesQueryParams } from './Models/get-companies-query-params';

@Injectable({
  providedIn: 'root'
})
export class AdminDashboardService {

  constructor(
    private readonly _repository: AdminDashboardApiRepositoryService
  ) { }

  public getAccounts(
    params: GetAccountsQueryParams
  ): Observable<GetAccountsResponse> {
    return this._repository.getAccounts(params);
  }

  public getCompanies(
    params: GetCompaniesQueryParams
  ): Observable<GetCompaniesResponse> {
    return this._repository.getCompanies(params);
  }
}
