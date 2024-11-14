import { Component, Output, EventEmitter } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { FormComponent } from '../../components/form-elements/form/form.component';
import { FormInputComponent } from '../../components/form-elements/form-input/form-input.component';
import { FormButtonComponent } from '../../components/form-elements/form-button/form-button.component';
import { FormCheckboxComponent } from '../../components/form-elements/form-checkbox/form-checkbox.component';

@Component({
  selector: 'app-register-others-form',
  standalone: true,
  imports: [FormComponent, FormInputComponent, FormButtonComponent, FormCheckboxComponent],
  templateUrl: './register-others-form.component.html',
  styles: ``
})
export class RegisterOthersFormComponent {
  @Output() onSubmit = new EventEmitter<any>();

  public readonly formField: any = {
    firstName: {
      name: "firstName",
      required: "First Name is required",
      pattern: "First Name should contain only letters"
    },
    lastName: {
      name: "lastName",
      required: "Last Name is required",
      pattern: "Last Name should contain only letters"
    },
    email: {
      name: "email",
      required: "Email is required",
      email: "Email is invalid"
    },
    password: {
      name: "password",
      required: "Password is required"
    },
    home_owner:{
      name: "home_owner"
    }
  }

  registerForm = new FormGroup({
    [this.formField.firstName.name]: new FormControl("", [
      Validators.required,
      Validators.pattern(/^[a-zA-Z\s]*$/)
    ]),
    [this.formField.lastName.name]: new FormControl("", [
      Validators.required,
      Validators.pattern(/^[a-zA-Z\s]*$/)
    ]),
    [this.formField.email.name]: new FormControl("", [
      Validators.required, Validators.email
    ]),
    [this.formField.password.name]: new FormControl("", [
      Validators.required
    ]),
    [this.formField.home_owner.name]: new FormControl(false)
  });

  public onLocalSubmit() {
    const isValid = this.registerForm.valid;

    if(!isValid){
      this.registerForm.markAllAsTouched();
      return;
    }

    this.onSubmit.emit(this.registerForm.value);
    this.registerForm.reset();
  }
}
