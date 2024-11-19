import { Component, Output, Input, EventEmitter } from '@angular/core';
import { InputComponent } from "../../components/input/input.component";
import { DropdownComponent } from "../../components/dropdown/dropdown.component";
import { SliderComponent } from "../../components/slider/slider.component";

@Component({
  selector: 'app-device-card-gallery-filters',
  standalone: true,
  imports: [InputComponent, DropdownComponent, SliderComponent],
  templateUrl: './device-card-gallery-filters.component.html',
  styles: `div { display: flex;
    justify-content: space-between;
     margin: auto;
     max-height: 15rem;}`
})
export class DeviceCardGalleryFiltersComponent {
  @Input({ required: true }) deviceTypes!: string[];

  @Output() nameChange = new EventEmitter<string>();
  @Output() companyNameChange = new EventEmitter<string>();
  @Output() modelChange = new EventEmitter<string>();
  @Output() deviceTypeChange = new EventEmitter<string>();
  @Output() pageSizeChange = new EventEmitter<number>();

  public onDeviceNameChange(event: any) {
    this.nameChange.emit(event);
  }

  public onCompanyNameChange(event: any) {
    this.companyNameChange.emit(event);
  }

  public onModelChange(event: any) {
    this.modelChange.emit(event);
  }

  public onDeviceTypeChange(event: any) {
    this.deviceTypeChange.emit(event);
  }

  public onPageSizeChange(event: any) {
    this.pageSizeChange.emit(event);
  }
}
