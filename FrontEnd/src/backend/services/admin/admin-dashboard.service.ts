import { Injectable } from '@angular/core';
import { AdminDashboardApiRepositoryService } from '../../repositories/admin-dashboard-api-repository.service';
import { GetAccountsQueryParams } from './Models/get-accounts-query-params';
import { Observable } from 'rxjs';
import { GetAccountsResponse } from './Models/get-accounts-response';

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
}
