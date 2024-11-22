import {Component, EventEmitter, Input, Output} from '@angular/core';
import {DeviceInfoResponse} from '../../backend/services/devices/models/device-info-response';
import {DeviceCardComponent} from "../device-card/device-card.component";
import {NgFor, NgIf} from '@angular/common';

@Component({
    selector: 'app-device-card-gallery',
    standalone: true,
    imports: [DeviceCardComponent, NgFor, NgIf],
    templateUrl: './device-card-gallery.component.html',
    styles: `div {
        padding-bottom: 10px;
    }`
})
export class DeviceCardGalleryComponent {
    @Input({required: true}) devices!: DeviceInfoResponse[];
    @Input({required: true}) canAddToHome!: boolean;
    @Output() onDeviceClick = new EventEmitter<DeviceInfoResponse>();
        
    deviceClick(device: DeviceInfoResponse) {
        this.onDeviceClick.emit(device);
    }
}
