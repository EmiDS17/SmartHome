import { Component, Input } from '@angular/core';
import { DeviceInfoResponse } from '../../backend/services/devices/models/device-info-response';

@Component({
  selector: 'app-device-card',
  standalone: true,
  imports: [],
  templateUrl: './device-card.component.html',
  styles: `div {
    border-top-left-radius: 0%;
    border-top-right-radius: 0%;
  }`
})
export class DeviceCardComponent {
@Input({required: true}) device!: DeviceInfoResponse;
}
