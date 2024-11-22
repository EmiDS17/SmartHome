import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { HttpClient, HttpParams } from '@angular/common/http';
import environments from '../../environments';
import { GetAccountsQueryParams } from '../services/admin/Models/get-accounts-query-params';
import { Observable } from 'rxjs';
import { GetAccountsResponse } from '../services/admin/Models/get-accounts-response';
import { GetCompaniesResponse } from '../services/admin/Models/get-companies-response';
import { GetCompaniesQueryParams } from '../services/admin/Models/get-companies-query-params';

@Injectable({
  providedIn: 'root'
})
export class AdminDashboardApiRepositoryService extends ApiRepository{

  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api', http);
  }

  public getAccounts(
    params: GetAccountsQueryParams
  ): Observable<GetAccountsResponse> {
    
    let queryParams = new HttpParams()
    .set('pageNumber', params.pageNumber)
    .set('pageSize', params.pageSize);

    if(params.role){
      queryParams = queryParams.set('role', params.role);
    }

    if(params.fullName){
      queryParams = queryParams.set('fullName', params.fullName);
    }
    
    console.log(queryParams.toString());
    return this.get<any>('user/paginated', queryParams.toString());
  }

  public getCompanies(
    params: GetCompaniesQueryParams
  ): Observable<GetCompaniesResponse> {
    
    let queryParams = new HttpParams()
    .set('pageNumber', params.pageNumber)
    .set('pageSize', params.pageSize);

    if(params.companyName){
      queryParams = queryParams.set('companyName', params.companyName);
    }

    if(params.ownerFullName){
      queryParams = queryParams.set('ownerFullName', params.ownerFullName);
    }
    
    console.log(queryParams.toString());
    return this.get<any>('company/paginated', queryParams.toString());
  }
}
