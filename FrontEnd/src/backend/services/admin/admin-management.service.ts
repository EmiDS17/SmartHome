import { Injectable } from '@angular/core';
import { AdminManagementApiRepositoryService } from '../../repositories/admin-management-api-repository.service';
import { Observable } from 'rxjs';
import { CreateOthersModel } from './Models/create-others-model';
import { DeleteAdminModel } from './Models/delete-admin-model';

@Injectable({
  providedIn: 'root'
})
export class AdminManagementService {

  constructor(private readonly _repository: AdminManagementApiRepositoryService) { }
  
  public registerAdmin(
    data: CreateOthersModel
  ): Observable<void> {
    return this._repository.registerAdmin(data);
  }

  public registerCompanyOwner(
    data: CreateOthersModel
  ): Observable<void> {
    return this._repository.registerCompanyOwner(data);
  }

  public deleteAdmin(
    data: DeleteAdminModel
  ): Observable<void> {
    return this._repository.deleteAdmin(data);
  }
}
