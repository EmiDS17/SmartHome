import { Component, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { CheckboxComponent } from '../../checkbox/checkbox.component';

@Component({
  selector: 'app-form-checkbox',
  standalone: true,
  imports: [CheckboxComponent],
  templateUrl: './form-checkbox.component.html',
  styles: ``
})
export class FormCheckboxComponent {
  @Input({ required: true}) label!: string;
  @Input({ required: true}) name!: string;
  @Input({ required: true}) form!: FormGroup;

  get value() {
    return this.form.get(this.name)!.value;
  }

  set value(value: boolean) {
    this.form.get(this.name)!.setValue(value);
  }

  onValueChange(value: boolean) {
    this.value = value;
  }
}
