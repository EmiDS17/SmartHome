import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {RouterModule, Routes} from "@angular/router";
import {
    HomeOwnerHomeInfoTabsComponent
} from "../../../../layouts/home-owner-home-info-tabs/home-owner-home-info-tabs.component";
import {HomeDevicesComponent} from "./home-devices/home-devices.component";
import {HomeMembersComponent} from "./home-members/home-members.component";

const routes: Routes = [{
    path: '',
    component: HomeOwnerHomeInfoTabsComponent,
    children: [
        {path: 'homeDevices',
        component : HomeDevicesComponent},
        {
            path: 'homeMembers',
            component: HomeMembersComponent
        }
    ]
}
]

@NgModule({
    declarations: [],
    imports: [
        CommonModule,
        RouterModule.forChild(routes)
    ]
})
export class HomeInfoRoutingModule {
}
