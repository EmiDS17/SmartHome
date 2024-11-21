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
  
  public getDeviceImporters() : Observable<string[]>{
    return this._repository.getDeviceImporters() as Observable<string[]>;
  }
  
    public getImporterFields(importerName: string){
        return this._repository.getImporterFields(importerName);
    }
    
    public importDevices(importerName: string, data: any){
      const message = {
        parameters: data
      };
        return this._repository.importDevices(importerName, message);
    }
  
}
