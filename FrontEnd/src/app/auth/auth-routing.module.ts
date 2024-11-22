import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginPageComponent } from './login-page/login-page.component';
import { noAuthGuard } from '../../guards/no-auth.guard';

const routes: Routes = [
  {
    path: 'login',
    canActivate: [noAuthGuard],
    component: LoginPageComponent,
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AuthRoutingModule { }
