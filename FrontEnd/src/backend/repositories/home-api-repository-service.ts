import {HttpClient, HttpErrorResponse} from '@angular/common/http';
import {Injectable} from '@angular/core';
import {Observable, throwError} from 'rxjs';
import ApiRepository from './api-repository';
import environments from '../../environments';
import {UserLoggedModel} from "../services/session/models/user-logged-model";
import {HomeDataModel} from "../services/home/models/home-data-model";
import {HomeCreateModel} from "../services/home/models/home-create-model";
import {HomeDeviceModel} from "../services/home/models/home-device-model";
import {HomeMemberModel} from "../services/home/models/home-member-model";
import {HomePermitsModel} from "../services/home/models/home-permits-model";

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
        return this.post(userId,"home/"+homeId + "/notifications/" + userId);
    }
    

    protected override handleError(error: HttpErrorResponse) {
        console.error(error);
        return super.handleError(error);
    }
}   