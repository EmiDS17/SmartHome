import { Injectable } from '@angular/core';
import ApiRepository from './api-repository';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import environments from '../../environments';
import { GetDevicesQueryParams } from '../services/devices/models/get-devices-query-params';
import { GetDevicesResponse } from '../services/devices/models/get-devices-response';

@Injectable({
  providedIn: 'root'
})
export class DeviceCatalogApiRepositoryService extends ApiRepository{

  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api', http);
  }

  public getDevices(
    params: GetDevicesQueryParams
  ): Observable<GetDevicesResponse> {
    
    let queryParams = new HttpParams()
    .set('page', params.page)
    .set('pageSize', params.pageSize);

    if(params.name){
      queryParams = queryParams.set('name', params.name);
    }

    if(params.model){
      queryParams = queryParams.set('model', params.model);
    }

    if(params.companyName){
      queryParams = queryParams.set('companyName', params.companyName);
    }

    if(params.deviceType){
      queryParams = queryParams.set('deviceType', params.deviceType);
    }
    
    console.log(queryParams.toString());
    return this.get<any>('device/pdevices', queryParams.toString());
  }

  public getDeviceTypes(): Observable<string[]> {
    return this.get<any>('device/deviceTypes');
  }
}
