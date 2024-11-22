import { NgModule } from '@angular/core';
import { RouterModule, Routes } from "@angular/router";
import { CommonModule } from '@angular/common';
import { CreateHomeComponent } from "./create-home/create-home.component";


const routes: Routes = [
    {
        path: '',
        component: CreateHomeComponent,
    }];

@NgModule({
    declarations: [],
    imports: [
        CommonModule,
        RouterModule.forChild(routes),
    ]
})
export class CreateHomeRoutingModule {

}
