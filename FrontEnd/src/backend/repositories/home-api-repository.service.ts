import {HttpClient, HttpErrorResponse} from '@angular/common/http';
import {Injectable} from '@angular/core';
import {Observable, throwError} from 'rxjs';
import ApiRepository from './api-repository';
import environments from '../../environments';
import {HomeDataModel} from "../services/home/models/home-data-model";
import {HomeCreateModel} from "../services/home/models/home-create-model";
import {HomeDeviceModel} from "../services/home/models/home-device-model";
import {HomeMemberModel} from "../services/home/models/home-member-model";
import {HomePermitsModel} from "../services/home/models/home-permits-model";
import {NotificationModel} from "../services/models/notification-model";
import {HomeAliasModel} from "../services/home/models/home-alias-model";

@Injectable({
    providedIn: 'root'
})
export class HomeApiRepositoryService extends ApiRepository {
    constructor(http: HttpClient) {
        super(environments.smartHomeApi, 'api', http);
    }


    public createHome(
        args: HomeCreateModel
    ): Observable<HomeDataModel> {
        return this.post(args, 'home/create');
    }

    public getUserHomes(): Observable<HomeDataModel[]> {
        return this.get('home/userHomes');
    }

    public getHomeDevices(homeId: string): Observable<HomeDeviceModel[]> {
        console.log("home/" + homeId + "/devices")
        return this.get("home/" + homeId + "/devices");
    }

    public getHomeMembers(homeId: string): Observable<HomeMemberModel[]> {
        return this.get("home/" + homeId + "/members");
    }

    public getHome(homeId: string): Observable<HomeDataModel> {
        return this.get("home/" + homeId);
    }

    public addMember(homeId: string, userId: string, permits: HomePermitsModel): Observable<HomeMemberModel> {
        return this.post(permits, "home/" + homeId + "/members/" + userId);
    }

    public receiveNotification(homeId: string, userId: string): Observable<HomeMemberModel> {
        console.log("home/" + homeId + "/notifications");
        console.log(userId);
        return this.post(userId, "home/" + homeId + "/notifications/" + userId);
    }

    public markNotificationAsRead(notificationId: string) {
        return this.putById(notificationId, null, "user/notification/" + notificationId + "/read");
    }

    public getNotifications(): Observable<NotificationModel[]> {
        return this.get("user/notifications");
    }
    
    public changeName(hardwareId: string, alias: HomeAliasModel){
        console.log(alias)
        return this.post(alias,"home/homeDevices/"+hardwareId+"/changeAlias");
    }

    public addDevice(homeId: string, deviceId: string, alias: string) {
        return this.post(alias, "home/" + homeId + "/device/" + deviceId);
    }
    
    public addToRoom(homeId: string, hardwareId: { Id: string}, roomName: string) {
        console.log(hardwareId);
        return this.post(hardwareId, "home/" + homeId + "/rooms/" + roomName + "/addDevice");
    }

    protected override handleError(error: HttpErrorResponse) {
        console.error(error);
        return super.handleError(error);
    }
}   