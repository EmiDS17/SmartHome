import { Injectable } from '@angular/core';
import { CreateCompanyApiRepositoryService } from '../../repositories/create-company-api-repository.service';
import { Observable } from 'rxjs';
import { CompanyModelValidators } from './models/company-model-validators-response';
import { CreateCompanyModel } from './models/create-company-model';

@Injectable({
  providedIn: 'root'
})
export class CreateCompanyService {

  constructor(private readonly _repository: CreateCompanyApiRepositoryService) { }

  public getModelValidators(): Observable<CompanyModelValidators> {
    return this._repository.getModelValidators();
  }

  public createCompany(data: CreateCompanyModel): Observable<any> {
    return this._repository.createCompany(data);
  }
}
