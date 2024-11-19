import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {MyHomesRoutingModule} from "./my-homes-routing.module";
import { HomeDisplayComponent } from './home-display/home-display.component';
import {HomeCardGridComponent} from "../../../business-components/home-card-grid/home-card-grid.component";

@NgModule({
    declarations: [
    HomeDisplayComponent,
  ],
    imports: [
        MyHomesRoutingModule,
        CommonModule,
        HomeCardGridComponent
    ]
})
export class MyHomesModule {
}
