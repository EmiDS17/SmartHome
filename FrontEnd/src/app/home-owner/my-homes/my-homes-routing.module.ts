import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {Routes, RouterModule} from "@angular/router";
import {HomeOwnerHomeTabsComponent} from "../../../layouts/homeOwner-home-tabs/home-owner-home-tabs.component";
import {HomeDisplayComponent} from "./home-display/home-display.component";
import {ButtonComponent} from "../../../components/button/button.component";
import {MyNotificationsComponent} from "./my-notifications/my-notifications.component";


const routes: Routes = [
    {
        path: '',
        component: HomeOwnerHomeTabsComponent,
        children: [
            {
                path: 'display',
                component: HomeDisplayComponent
            },
            {
                path: 'notifications',
                component: MyNotificationsComponent
            }

        ]

    }, {
        path: ':id',
        loadChildren: () => import('./home-info/home-info.module').then(m => m.HomeInfoModule)
    }

]

@NgModule({
    declarations: [],
    imports: [
        CommonModule,
        RouterModule.forChild(routes)
    ],
    exports: [RouterModule]
})
export class MyHomesRoutingModule {
}
