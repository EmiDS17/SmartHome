import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { GetDevicesResponse } from './models/get-devices-response';
import { GetDevicesQueryParams } from './models/get-devices-query-params';
import { DeviceCatalogApiRepositoryService } from '../../repositories/device-catalog-api-repository.service';

@Injectable({
  providedIn: 'root'
})
export class DeviceCatalogService {

  constructor(
    private readonly _repository: DeviceCatalogApiRepositoryService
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
