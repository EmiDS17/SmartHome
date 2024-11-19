import {Component, EventEmitter, Input, input, OnInit, Output} from '@angular/core';
import {NotificationItemComponent} from "./notification-item/notification-item.component";
import {NotificationModel} from "../../backend/services/models/notification-model";
import {NgForOf, NgIf} from "@angular/common";

@Component({
    selector: 'app-notification-list',
    standalone: true,
    imports: [
        NotificationItemComponent,
        NgForOf,
        NgIf
    ],
    templateUrl: './notification-list.component.html',
    styles: ``
})
export class NotificationListComponent implements OnInit {
    @Input() notifications: NotificationModel[] = [];
    @Output() onNotificationClick = new EventEmitter<string>();
    newNotifications: NotificationModel[] = [];
    viewedNotifications: NotificationModel[] = [];

    ngOnInit() {
        for (let notification of this.notifications) {
            if (notification.isRead) {
                this.viewedNotifications.push(notification);
            } else {
                this.newNotifications.push(notification);
            }
        }
    }


    handleNotificationClick(notificationId: string) {
        this.onNotificationClick.emit(notificationId);
    }
}
