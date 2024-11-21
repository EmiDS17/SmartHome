import {Injectable} from '@angular/core';
import ApiRepository from './api-repository';
import {HttpClient, HttpErrorResponse} from '@angular/common/http';
import environments from '../../environments';
import {CreateGenericDeviceModel} from '../services/devices/models/create-generic-device-model';
import {Observable, throwError} from 'rxjs';
import {CreateCameraModel} from '../services/devices/models/create-camera-model';

@Injectable({
    providedIn: 'root'
})
export class RegisterDeviceApiRepositoryService extends ApiRepository {

    constructor(http: HttpClient) {
        super(environments.smartHomeApi, 'api', http);
    }

    public registerWindowSensor(
        args: CreateGenericDeviceModel
    ): Observable<void> {
        return this.post(args, 'device/windowSensor');
    }

    public registerCamera(
        args: CreateCameraModel
    ): Observable<void> {
        return this.post(args, 'device/camera');
    }

    public registerLamp(
        args: CreateGenericDeviceModel
    ): Observable<void> {
        return this.post(args, 'device/lamp');
    }

    public registerMovementSensor(
        args: CreateGenericDeviceModel
    ): Observable<void> {
        return this.post(args, 'device/movementSensor');
    }

    public getDeviceImporters() {
        return this.get('device/importers');
    }

    public getImporterFields(importerName: string) {
        return this.get('device/importers/' + importerName + '/getParameters');
    }

    public importDevices(importerName: string, data: any) {
        return this.post(data, 'device/importers/' + importerName + '/importDevices');
    
    }

    protected override handleError(error: HttpErrorResponse) {
        console.error(error);
        if (!(error.error instanceof ErrorEvent)) {
            if (error.status === 400) {
                return throwError(error.error.details || 'Unauthorized access');
            }
        }
        return super.handleError(error);
    }


}
