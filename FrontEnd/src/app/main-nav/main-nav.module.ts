import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MainNavComponent } from './main-nav.component';
import { ButtonComponent } from '../../components/button/button.component';
import { AdminMenuComponent } from '../../business-components/admin-menu/admin-menu.component';
import { HomeOwnerMenuComponent } from '../../business-components/home-owner-menu/home-owner-menu.component';
import { CompanyOwnerMenuComponent } from '../../business-components/company-owner-menu/company-owner-menu.component';



@NgModule({
  declarations: [MainNavComponent],
  imports: [
    CommonModule,
    AdminMenuComponent,
    HomeOwnerMenuComponent,
    CompanyOwnerMenuComponent,
    ButtonComponent,
  ],
  exports: [MainNavComponent]
})
export class MainNavModule { }
