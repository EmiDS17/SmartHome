import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import environments from '../../environments';
import { Observable, throwError } from 'rxjs';
import { CreateOthersModel } from '../services/admin/Models/create-others-model';
import { DeleteAdminModel } from '../services/admin/Models/delete-admin-model';

@Injectable({
  providedIn: 'root'
})
export class AdminManagementApiRepositoryService extends ApiRepository {

  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api/user', http);
  }

  public registerAdmin(
    data: CreateOthersModel
  ): Observable<void> {
    return this.post(data, 'adminAccount');
  }

  public registerCompanyOwner(
    data: CreateOthersModel
  ): Observable<void> {
    return this.post(data, 'companyOwner');
  }

  public deleteAdmin(
    data: DeleteAdminModel
  ): Observable<void> {
    return this.delete(`admin/${data.email}`);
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
