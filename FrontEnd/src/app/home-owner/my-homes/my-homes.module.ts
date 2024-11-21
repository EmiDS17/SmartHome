import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {MyHomesRoutingModule} from "./my-homes-routing.module";
import { HomeDisplayComponent } from './home-display/home-display.component';
import {HomeCardGridComponent} from "../../../business-components/home-card-grid/home-card-grid.component";
import { MyNotificationsComponent } from './my-notifications/my-notifications.component';
import {NotificationListComponent} from "../../../business-components/notification-list/notification-list.component";
import {FormsModule} from "@angular/forms";
import {DropdownComponent} from "../../../components/dropdown/dropdown.component";
import {ErrorModalComponent} from "../../../components/error-modal/error-modal.component";
import {SuccessModalComponent} from "../../../components/success-modal/success-modal.component";

@NgModule({
    declarations: [
    HomeDisplayComponent,
    MyNotificationsComponent,
  ],
    imports: [
        MyHomesRoutingModule,
        CommonModule,
        HomeCardGridComponent,
        NotificationListComponent,
        FormsModule,
        DropdownComponent,
        ErrorModalComponent,
        SuccessModalComponent
    ]
})
export class MyHomesModule {
}
