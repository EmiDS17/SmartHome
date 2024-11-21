import {Component, OnInit} from '@angular/core';
import {NotificationModel} from "../../../../backend/services/models/notification-model";
import {HomeService} from "../../../../backend/services/home/home.service";
import {GetNotificationsQueryParams} from "../../../../backend/services/models/get-notifications-query-params";
import {combineLatest, of, takeUntil} from 'rxjs';
import {catchError} from 'rxjs/operators';
import {DeviceCatalogService} from "../../../../backend/services/devices/device-catalog.service";

@Component({
    selector: 'app-my-notifications',
    templateUrl: './my-notifications.component.html',
    styleUrl: `my-notifications.component.css`
})
export class MyNotificationsComponent implements OnInit {
    readNotifications: NotificationModel[] = [];
    unReadNotifications: NotificationModel[] = [];
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;
    DeviceType: string | undefined = undefined;
    Date: Date | undefined = undefined;
    DeviceTypes: string[] = [];

    constructor(private readonly _homeService: HomeService,
                private readonly _deviceService: DeviceCatalogService) {

    }

    ngOnInit() {
        this.getNotifications();
        this.getDeviceTypes()
    }

    markAsRead(notificationId: string) {
        this.creatingStatus = {loading: true};
        this._homeService.markNotificationAsRead(notificationId).subscribe({
            next: () => {
                this.getNotifications();
            },
            error: (error) => {
                this.creatingStatus = {error};
                console.log(error);
            },
        });
    }

    getNotifications() {
        this.creatingStatus = {loading: true};

        const readParams: GetNotificationsQueryParams = {
            DeviceType: undefined,
            CreationTime: undefined,
            IsRead: "true"
        } as GetNotificationsQueryParams;

        const unReadParams: GetNotificationsQueryParams = {
            DeviceType: undefined,
            CreationTime: undefined,
            IsRead: "false"
        } as GetNotificationsQueryParams;

        combineLatest([
            this._homeService.getNotifications(readParams).pipe(
                catchError((error) => {
                    console.error('Error al obtener notificaciones leídas', error);
                    return of([]);
                })
            ),
            this._homeService.getNotifications(unReadParams).pipe(
                catchError((error) => {
                    console.error('Error al obtener notificaciones no leídas', error);
                    return of([]);
                })
            )
        ]).subscribe({
            next: ([readResponse, unReadResponse]) => {
                this.readNotifications = readResponse as NotificationModel[];
                this.unReadNotifications = unReadResponse as NotificationModel[];
                this.creatingStatus = null;
            },
            error: (error) => {
                this.creatingStatus = {error: 'Ocurrió un error al obtener las notificaciones'};
                console.error(error);
            }
        });
    }


    getDate(): string | undefined {
        if(this.Date === undefined) return undefined
        const date = this.Date?.toString().split("-")
        const day = date![2]
        const month = date![1]
        const year = date![0]
        return day + "/" + month + "/" + year;
    }

    getDeviceTypes(): void {
        this._deviceService.getDeviceTypes()
            .subscribe({
                next: (response: string[]) => {
                    this.DeviceTypes = response
                },
                error: (error: any) => {
                }
            });
    }
    
    clearFilters(){
        this.DeviceType = undefined
        this.Date = undefined
        this.getNotifications()
    }
    getType(type : any){
        this.DeviceType = type.target.value;
    }

    getFilteredNotifications() {

        this.creatingStatus = {loading: true}
        const formatedDate = this.Date;

        const readParams: GetNotificationsQueryParams = {
            DeviceType: this.DeviceType,
            CreationTime: formatedDate,
            IsRead: "true"
        } as GetNotificationsQueryParams;

        const unReadParams: GetNotificationsQueryParams = {
            DeviceType: this.DeviceType,
            CreationTime: formatedDate,
            IsRead: "false"
        } as GetNotificationsQueryParams;

        combineLatest([
            this._homeService.getNotifications(readParams).pipe(
                catchError((error) => {
                    console.error('Error al obtener notificaciones leídas', error);
                    return of([]);
                })
            ),
            this._homeService.getNotifications(unReadParams).pipe(
                catchError((error) => {
                    console.error('Error al obtener notificaciones no leídas', error);
                    return of([]);
                })
            )
        ]).subscribe({
            next: ([readResponse, unReadResponse]) => {
                this.readNotifications = readResponse as NotificationModel[];
                this.unReadNotifications = unReadResponse as NotificationModel[];
                this.creatingStatus = null;
            },
            error: (error) => {
                this.creatingStatus = {error: 'Ocurrió un error al obtener las notificaciones'};
                console.error(error);
            }
        });
    }

}

