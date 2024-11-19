import { Component, Input } from '@angular/core';
import { AbstractControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { InputComponent } from '../../input/input.component';

@Component({
  selector: 'app-form-input',
  templateUrl: './form-input.component.html',
  styles: ``,
  standalone: true,
  imports: [ReactiveFormsModule, InputComponent]
})
export class FormInputComponent {
  @Input() type: "text" | "password" | "number" = "text";
  @Input() label: string = "";
  @Input({ required: true}) name!: string;
  @Input({ required: true}) form!: AbstractControl;
  @Input({ required: true}) formField!: any;

  get error() {
    const control = this.form.get(this.name);
  
    if (!control?.errors || !control?.touched) {
      return null;
    }
  
    const errorKey = Object.keys(control.errors)[0];
  
    if (!this.formField[this.name]) {
      return errorKey;
    }
  
    return this.formField[this.name][errorKey] || `Unknown error: ${errorKey}`;
  }
  

  get value() {
    return this.form.get(this.name)!.value;
  }

  set value(value: string) {
    this.form.get(this.name)!.setValue(value);
  }
  
}
