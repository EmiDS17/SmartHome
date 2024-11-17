import { Injectable } from '@angular/core';
import { CreateCompanyApiRepositoryService } from '../../repositories/create-company-api-repository.service';
import { Observable } from 'rxjs';
import { CompanyModelValidators } from './models/company-model-validators-response';

@Injectable({
  providedIn: 'root'
})
export class CreateCompanyService {

  constructor(private readonly _repository: CreateCompanyApiRepositoryService) { }

  public getModelValidators(): Observable<CompanyModelValidators> {
    return this._repository.getModelValidators();
  }
}
