import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { HttpClient } from '@angular/common/http';
import environments from '../../environments';
import { Observable } from 'rxjs';
import { CompanyModelValidators } from '../services/company-owner/models/company-model-validators-response';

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
}
