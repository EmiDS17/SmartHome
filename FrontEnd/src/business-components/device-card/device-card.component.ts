import {Component, EventEmitter, Input, Output} from '@angular/core';
import { DeviceInfoResponse } from '../../backend/services/devices/models/device-info-response';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-device-card',
  standalone: true,
  imports: [NgIf],
  templateUrl: './device-card.component.html',
  styles: `div {
    border-top-left-radius: 0%;
    border-top-right-radius: 0%;
  }`
})
export class DeviceCardComponent {
@Input({required: true}) device!: DeviceInfoResponse;
@Input({required: true}) canAddToHome!: boolean;
@Output() onDeviceClick = new EventEmitter<DeviceInfoResponse>();



    constructor() {
    }
    
    deviceClick(device : DeviceInfoResponse){
        this.onDeviceClick.emit(this.device);
    }
}
