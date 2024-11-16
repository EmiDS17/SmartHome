import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { SessionApiRepositoryService } from '../../repositories/session-api-repository.service';
import { SessionCreatedModel } from './models/session-created-model';
import { UserCredentialsModel } from './models/user-credentials-model';

@Injectable({
  providedIn: 'root'
})
export class SessionService {
  constructor(private readonly _repository: SessionApiRepositoryService) {}

  public login(
    credentials: UserCredentialsModel
  ): Observable<SessionCreatedModel> {
    return this._repository
      .login(credentials)
      .pipe(tap((response) => {
        localStorage.setItem("token", response.token);
        localStorage.setItem("role", response.role);
    }));
  }
}
