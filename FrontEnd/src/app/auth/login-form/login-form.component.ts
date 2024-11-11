import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login-form',
  templateUrl: './login-form.component.html',
  styleUrl: './login-form.component.css'
})
export class LoginFormComponent {
  public readonly formField: any = {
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

  loginForm = new FormGroup({
    [this.formField.email.name]: new FormControl("", [
      Validators.required, Validators.email
    ]),
    [this.formField.password.name]: new FormControl("", [
      Validators.required
    ]),
  });

  constructor(private router: Router) {}

  public onSubmit(values: any) {
    const isValid = this.loginForm.valid;

    if(!isValid){
      this.loginForm.markAllAsTouched();
      return;
    }
      console.log(values);
      this.router.navigate(['']);

  }
}
