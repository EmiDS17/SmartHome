import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SessionCreatedModel } from '../services/session/models/session-created-model';
import { UserCredentialsModel } from '../services/session/models/user-credentials-model';
import ApiRepository from './api-repository';
import environments from '../../environments';

@Injectable({
  providedIn: 'root'
})
export class SessionApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api', http);
  }

  public login(
    credentials: UserCredentialsModel
  ): Observable<string> {
    return this.post(credentials, 'user/logIn');
  }
}
