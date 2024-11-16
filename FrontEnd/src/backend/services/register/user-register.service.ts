import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateUserModel } from './models/create-user-model';
import { UserRegisterApiRepositoryService } from '../../repositories/user-register-api-repository.service';

@Injectable({
  providedIn: 'root'
})
export class UserRegisterService {

  constructor(private readonly _repository: UserRegisterApiRepositoryService) {}

  public registerUser(
    data: CreateUserModel
  ): Observable<void> {
    return this._repository.registerUser(data);
  }
}
