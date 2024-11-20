import {Component, EventEmitter, Input, Output} from '@angular/core';
import {NotificationModel} from "../../../backend/services/models/notification-model";

@Component({
    selector: 'app-notification-item',
    standalone: true,
    imports: [],
    templateUrl: './notification-item.component.html',
    styleUrl: `notification-item-component.css`
})
export class NotificationItemComponent {
    @Input() notification: NotificationModel = {} as NotificationModel;
    @Output() onNotificationClick = new EventEmitter<string>();
    
    onButtonClick(): void {
        this.onNotificationClick.emit(this.notification!.id);
    }

    protected readonly EventEmitter = EventEmitter;
}
