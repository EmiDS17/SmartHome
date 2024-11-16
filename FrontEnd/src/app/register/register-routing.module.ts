import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RegisterPageComponent } from './register-page/register-page.component';
import { noAuthGuard } from '../../guards/no-auth.guard';

const routes: Routes = [
    {
        path: 'register',
        canActivate: [noAuthGuard],
        component: RegisterPageComponent,
    }]

@NgModule({
    declarations: [],
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class RegisterRoutingModule { }