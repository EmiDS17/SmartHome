import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { SessionApiRepositoryService } from '../../repositories/session-api-repository.service';
import { SessionCreatedModel } from './models/session-created-model';
import { UserCredentialsModel } from './models/user-credentials-model';
import { UserLoggedModel } from './models/user-logged-model';

@Injectable({
  providedIn: 'root'
})
export class SessionService {
  private readonly _userLogged$: BehaviorSubject<UserLoggedModel | null> =
  new BehaviorSubject<UserLoggedModel | null>(null);

get userLogged(): Observable<UserLoggedModel | null> {
  if (!this._userLogged$.value) {
    const token = localStorage.getItem("token");

    if (token) {
      const role = localStorage.getItem("role") || "";
      this._userLogged$.next({ token, role });
    }
  }

  return this._userLogged$.asObservable();
}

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

  public logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
  
    this._userLogged$.next(null);
  }
}
