import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { AuthModule } from './auth/auth.module';
import { MainNavModule } from './main-nav/main-nav.module';
import { RegisterModule } from './register/register.module';
import { AdminModule } from './admin/admin.module';
import { provideHttpClient } from '@angular/common/http';

@NgModule({
  declarations: [AppComponent],
  imports: [
    BrowserModule,
    ReactiveFormsModule,
    AuthModule,
    MainNavModule,
    RegisterModule,
    AdminModule,
    AppRoutingModule,
],
  providers: [provideHttpClient()],
  bootstrap: [AppComponent]
})
export class AppModule { }
