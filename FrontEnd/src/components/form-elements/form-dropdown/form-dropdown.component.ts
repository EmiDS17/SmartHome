import { Component, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { DropdownComponent } from "../../dropdown/dropdown.component";

@Component({
  selector: 'app-form-dropdown',
  standalone: true,
  imports: [DropdownComponent],
  templateUrl: './form-dropdown.component.html',
  styles: ``
})
export class FormDropdownComponent {
  @Input() label: string | null = null;
  @Input({ required: true }) options!: Array<string>;
  @Input() placeholder: string | null = null;
  @Input() emptyMessage = 'No options found';

  @Input({ required: true}) name!: string;
  @Input({ required: true}) form!: FormGroup;
  @Input({ required: true}) formField!: any;

  get error(){
    const control = this.form.get(this.name);

    if (!control?.errors || !control?.touched) {
      return null;
    }

    const errorKey = Object.keys(control.errors)[0];

    return this.formField[this.name][errorKey];
  }

  get value() {
    return this.form.get(this.name)!.value;
  }

  set value(value: string) {
    this.form.get(this.name)!.setValue(value);
  }

  onValueChange(value: string) {
    this.value = value;
  }
}
