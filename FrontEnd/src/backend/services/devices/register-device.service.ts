import { Injectable } from '@angular/core';
import { RegisterDeviceApiRepositoryService } from '../../repositories/register-device-api-repository.service';
import { CreateGenericDeviceModel } from './models/create-generic-device-model';
import { Observable } from 'rxjs';
import { CreateCameraModel } from './models/create-camera-model';

@Injectable({
  providedIn: 'root'
})
export class RegisterDeviceService {

  constructor(
    private _repository: RegisterDeviceApiRepositoryService
  ) { }

  public registerWindowSensor(
    args: CreateGenericDeviceModel
  ): Observable<void> {
    return this._repository.registerWindowSensor(args);
  }

  public registerCamera(
    args: CreateCameraModel
  ): Observable<void> {
    return this._repository.registerCamera(args);
  }

  public registerLamp(
    args: CreateGenericDeviceModel
  ): Observable<void> {
    return this._repository.registerLamp(args);
  }

  public registerMovementSensor(
    args: CreateGenericDeviceModel
  ): Observable<void> {
    return this._repository.registerMovementSensor(args);
  }
}
