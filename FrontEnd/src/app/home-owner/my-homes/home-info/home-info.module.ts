import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {HomeInfoRoutingModule} from "./home-info-routing.module";
import { HomeDevicesComponent } from './home-devices/home-devices.component';
import {
    HomeDeviceCardGridComponent
} from "../../../../business-components/home-device-card-grid/home-device-card-grid.component";
import { HomeMembersComponent } from './home-members/home-members.component';
import { AddMemberComponent } from './home-members/add-member/add-member.component';
import { DisplayMembersComponent } from './home-members/display-members/display-members.component';
import {FormsModule, ReactiveFormsModule} from "@angular/forms";
import {FormButtonComponent} from "../../../../components/form-elements/form-button/form-button.component";
import {FormComponent} from "../../../../components/form-elements/form/form.component";
import {FormInputComponent} from "../../../../components/form-elements/form-input/form-input.component";
import {InputComponent} from "../../../../components/input/input.component";
import {ErrorModalComponent} from "../../../../components/error-modal/error-modal.component";
import {SuccessModalComponent} from "../../../../components/success-modal/success-modal.component";
import {DropdownComponent} from "../../../../components/dropdown/dropdown.component";


@NgModule({
    declarations: [
    HomeDevicesComponent,
    HomeMembersComponent,
    AddMemberComponent,
    DisplayMembersComponent
  ],
    imports: [
        CommonModule,
        HomeInfoRoutingModule,
        HomeDeviceCardGridComponent,
        ReactiveFormsModule,
        FormButtonComponent,
        FormComponent,
        FormInputComponent,
        InputComponent,
        FormsModule,
        ErrorModalComponent,
        SuccessModalComponent,
        DropdownComponent
    ]
})
export class HomeInfoModule {
}
