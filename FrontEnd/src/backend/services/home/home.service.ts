import {Injectable} from '@angular/core';
import {BehaviorSubject, Observable, tap} from 'rxjs';
import {HomeApiRepositoryService} from "../../repositories/home-api-repository.service";
import {HomeCreateModel} from "./models/home-create-model";
import {HomeDataModel} from "./models/home-data-model";
import {HomeDeviceModel} from "./models/home-device-model";
import {HomeMemberModel} from "./models/home-member-model";
import {HomePermitsModel} from "./models/home-permits-model";
import {HomeAliasModel} from "./models/home-alias-model";
import {GetNotificationsQueryParams} from "../models/get-notifications-query-params";

@Injectable({
    providedIn: 'root'
})
export class HomeService {

    constructor(private readonly _repository: HomeApiRepositoryService) {
    }

    public createHome(
        args: HomeCreateModel
    ): Observable<HomeDataModel> {
        return this._repository
            .createHome(args)
    }

    public getUserHomes(): Observable<HomeDataModel[]> {
        return this._repository
            .getUserHomes()
    }

    public getHomeDevices(homeId: string): Observable<HomeDeviceModel[] | null> {
        return this._repository
            .getHomeDevices(homeId)
    }

    public getHomeDevicesByRoom(homeId: string, roomName: string): Observable<HomeDeviceModel[] | null> {
        return this._repository
            .getHomeDevicesByRoom(homeId, roomName)
    }

    public getHomeMembers(homeId: string): Observable<HomeMemberModel[] | null> {
        return this._repository
            .getHomeMembers(homeId)
    }

    public getHome(homeId: string): Observable<HomeDataModel> {
        return this._repository
            .getHome(homeId)
    }

    public addMember(homeId: string, userId: string, permits: HomePermitsModel) {
        return this._repository
            .addMember(homeId, userId, permits)
    }

    public receiveNotification(homeId: string, userId: string) {
        return this._repository
            .receiveNotification(homeId, userId)
    }

    public markNotificationAsRead(notificationId: string) {
        return this._repository
            .markNotificationAsRead(notificationId)
    }

    public getNotifications(params: GetNotificationsQueryParams) {
        return this._repository
            .getNotifications(params);
    }

    public changeAlias(hardwareId: string, alias: HomeAliasModel) {
        return this._repository
            .changeName(hardwareId, alias)
    }

    public addDevice(homeId: string, deviceId: string, alias: string) {
        return this._repository
            .addDevice(homeId, deviceId, alias)
    }

    public addToRoom(homeId: string, hardwareId: { Id: string }, roomName: string) {
        return this._repository
            .addToRoom(homeId, hardwareId, roomName)
    }

}