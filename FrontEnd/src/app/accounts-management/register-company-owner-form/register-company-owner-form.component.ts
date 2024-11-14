import { Component } from '@angular/core';

@Component({
  selector: 'app-register-company-owner-form',
  templateUrl: './register-company-owner-form.component.html',
  styles: ``
})
export class RegisterCompanyOwnerFormComponent {

  public onSubmit(value: any) {
    console.log(value);
  }
}
