import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { SessionCreatedModel } from '../services/session/models/session-created-model';
import { UserCredentialsModel } from '../services/session/models/user-credentials-model';
import ApiRepository from './api-repository';
import environments from '../../environments';

@Injectable({
  providedIn: 'root'
})
export class SessionApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api/user', http);
  }

  public login(
    credentials: UserCredentialsModel
  ): Observable<SessionCreatedModel> {
    return this.post(credentials, 'logIn');
  }

  protected override handleError(error: HttpErrorResponse) {
    console.error(error);
    if(!(error.error instanceof ErrorEvent)) {
      if(error.status === 401){
        return throwError(error.error.details || 'Unauthorized access');
      }
    }
    return super.handleError(error);
  }
}
