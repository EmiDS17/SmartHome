import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { UserRegisterService } from '../../../backend/services/register/user-register.service';
import { CreateUserModel } from '../../../backend/services/register/models/create-user-model';


@Component({
  selector: 'app-register-form',
  templateUrl: './register-form.component.html',
  styles: `.error-div { color: #ba1a1a; }
  div { padding-bottom: 1.5rem; }`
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

  registerStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(private router: Router,
    private readonly _userRegisterService: UserRegisterService
  ) {}

  public onSubmit(values: CreateUserModel) {
    this.registerStatus = { loading: true };

    this._userRegisterService.registerUser(values).subscribe({
      next: (response) => {
        this.registerStatus = null;
        this.router.navigate(['login']);
      },
      error: (error) => {
        this.registerStatus = { error };
        ui("#error");
      },
    });
  }
}
