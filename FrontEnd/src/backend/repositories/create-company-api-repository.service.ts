import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import environments from '../../environments';
import { Observable, throwError } from 'rxjs';
import { CompanyModelValidators } from '../services/company-owner/models/company-model-validators-response';
import { CreateCompanyModel } from '../services/company-owner/models/create-company-model';

@Injectable({
  providedIn: 'root'
})
export class CreateCompanyApiRepositoryService extends ApiRepository {

  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api', http);
  }

  public getModelValidators(): Observable<CompanyModelValidators> {
    return this.get<CompanyModelValidators>('company/modelValidators');
  }

  public createCompany(
    data: CreateCompanyModel
  ): Observable<any> {
    return this.post(data, 'company');
  }

  protected override handleError(error: HttpErrorResponse) {
    console.error(error);
    if(!(error.error instanceof ErrorEvent)) {
      if(error.status === 400){
        return throwError(error.error.details || 'Unauthorized access');
      }
    }
    return super.handleError(error);
  }
}
