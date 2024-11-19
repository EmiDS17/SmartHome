import {Component, OnInit} from '@angular/core';
import {NotificationModel} from "../../../../backend/services/models/notification-model";
import {HomeService} from "../../../../backend/services/home/home.service";

@Component({
    selector: 'app-my-notifications',
    templateUrl: './my-notifications.component.html',
    styles: ``
})
export class MyNotificationsComponent implements OnInit {
    notifications: NotificationModel[] = [{
        id: "id1",
        homeName: "homeName1",
        deviceAlias: "deviceAlias",
        notificationType: "notificationType",
        isRead: false
        
    },{
        id: "id2",
        homeName: "homeName2",
        deviceAlias: "deviceAlias",
        notificationType: "notificationType",
        isRead: true
    }]
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;


    constructor(private readonly _homeService: HomeService) {

    }

    ngOnInit() {
        this.getNotifications();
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
        this._homeService.getNotifications().subscribe({
            next: (response) => {
                this.creatingStatus = null;
            },
            error: (error) => {
                this.creatingStatus = {error};
                console.log(error);
            },
        });
    }


}

