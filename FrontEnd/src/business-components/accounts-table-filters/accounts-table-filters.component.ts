import { Component, Output, EventEmitter } from '@angular/core';
import { InputComponent } from "../../components/input/input.component";
import { SliderComponent } from "../../components/slider/slider.component";

@Component({
  selector: 'app-accounts-table-filters',
  standalone: true,
  imports: [InputComponent, SliderComponent],
  templateUrl: './accounts-table-filters.component.html',
  styles: `div { display: flex;
     justify-content: space-between;
      margin: 0 5%;
      max-height: 15rem; }`
})
export class AccountsTableFiltersComponent {
  @Output() roleChange = new EventEmitter<string>();
  @Output() fullNameChange = new EventEmitter<string>();
  @Output() pageSizeChange = new EventEmitter<number>();

  public onRoleChange(event: any) {
    this.roleChange.emit(event);
  }

  public onFullNameChange(event: any) {
    this.fullNameChange.emit(event);
  }

  public onPageSizeChange(event: any) {
    this.pageSizeChange.emit(event);
  }
}
