import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GetDevicesResponse } from './models/get-devices-response';
import { GetDevicesQueryParams } from './models/get-devices-query-params';
import { DeviceApiRepositoryService } from '../../repositories/device-api-repository.service';

@Injectable({
  providedIn: 'root'
})
export class DeviceService {

  constructor(
    private readonly _repository: DeviceApiRepositoryService
  ) { }

  public getDevices(
    params: GetDevicesQueryParams
  ): Observable<GetDevicesResponse> {
    return this._repository.getDevices(params);
  }

  public getDeviceTypes(): Observable<string[]> {
    return this._repository.getDeviceTypes();
  }
}
