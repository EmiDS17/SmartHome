import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-checkbox',
  standalone: true,
  imports: [],
  templateUrl: './checkbox.component.html',
  styles: `div { margin-bottom: 1.5rem; }`
})
export class CheckboxComponent {
 @Input({required: true}) label!: string;
 @Input({required: true}) value: boolean | null = null;

 @Output() valueChange = new EventEmitter<boolean>();

  public onValueChange(event: any) {
    this.valueChange.emit(event.target.checked);
  }
}
