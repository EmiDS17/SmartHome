import { Component } from '@angular/core';
// import ui from 'beercss'; ver por que cambia el tema a oscuro

@Component({
  selector: 'app-register-admin-form',
  templateUrl: './register-admin-form.component.html',
  styles: ``
})
export class RegisterAdminFormComponent {

  public onSubmit(values: any) {
    console.log(values);
    // ui("#snackbar", 4000); esta funcion despliega el mensaje de confirmacion por 4 segundos
  }
}
