import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { UserCredentialsModel } from '../../../backend/services/session/models/user-credentials-model';
import { SessionService } from '../../../backend/services/session/session.service';

@Component({
  selector: 'app-login-form',
  templateUrl: './login-form.component.html',
  styles: ``,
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
    },
  }

  loginForm = new FormGroup({
    [this.formField.email.name]: new FormControl("", [
      Validators.required, Validators.email
    ]),
    [this.formField.password.name]: new FormControl("", [
      Validators.required
    ]),
  });

  loginStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(private _router: Router,
    private readonly _sessionService: SessionService
  ) {}

  public onSubmit(values: UserCredentialsModel) {
    this.loginStatus = { loading: true };

    this._sessionService.login(values).subscribe({
      next: (response) => {
        this.loginStatus = null;

        this._router.navigate(['/']);
      },
      error: (error) => {
        this.loginStatus = { error };
      },
    });
  }

  // public onSubmit(values: any) {
  //   const isValid = this.loginForm.valid;

  //   if(!isValid){
  //     this.loginForm.markAllAsTouched();
  //     return;
  //   }
  //     console.log(values);
  //     this.router.navigate(['']);
  // }
}
