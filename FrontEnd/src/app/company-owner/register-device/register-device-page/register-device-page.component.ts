import { Component } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { DeviceTypeStatus } from '../../../catalog/catalog-page/models/device-type-status';
import { DeviceCatalogService } from '../../../../backend/services/devices/device-catalog.service';

@Component({
  selector: 'app-register-device-page',
  templateUrl: './register-device-page.component.html',
  styles: `article { min-height: 92vh }
  h2 { margin-bottom: 1.5rem; padding-bottom: 0.5rem; }
  div { width: 100%; max-width: 400px;}`
})
export class RegisterDevicePageComponent {
  deviceTypeStatus: DeviceTypeStatus = {
    loading: true,
    deviceTypes: []
  };

  currentDeviceType$ = new Subject<string>();
  destroy$ = new Subject<void>();
  
  constructor(
    private readonly _devicesService: DeviceCatalogService
  ) { }

  ngOnInit(): void {
    this._devicesService.getDeviceTypes()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response: string[]) => {
          console.log(response);
          this.deviceTypeStatus = { deviceTypes: response };
        },
        error: (error: any) => {
          this.deviceTypeStatus = { deviceTypes: [], error };
          ui("#types-error");
        }
      });
    }

  onDeviceTypeChange(deviceType: any) {
    this.currentDeviceType$.next(deviceType.target.value);
  }
}
