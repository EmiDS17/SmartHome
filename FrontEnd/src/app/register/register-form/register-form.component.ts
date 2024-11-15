import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';


@Component({
  selector: 'app-register-form',
  templateUrl: './register-form.component.html',
  styles: ``
})
export class RegisterFormComponent {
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
  });

  constructor(private router: Router) {}

  public onSubmit(values: any) {
    const isValid = this.registerForm.valid;
    
    if(!isValid){
      this.registerForm.markAllAsTouched();
      return;
    }
    
    console.log(values);
    this.router.navigate(['login']);
  }
}
