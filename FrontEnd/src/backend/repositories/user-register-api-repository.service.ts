import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import environments from '../../environments';
import { CreateUserModel } from '../services/register/models/create-user-model';
import { Observable, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserRegisterApiRepositoryService extends ApiRepository {

  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api/user', http);
  }

  public registerUser(
    data: CreateUserModel
  ): Observable<void> {
    return this.post(data, 'homeOwner');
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
