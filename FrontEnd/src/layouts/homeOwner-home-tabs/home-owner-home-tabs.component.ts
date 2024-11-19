import {Component} from '@angular/core';
import {TabsComponent} from "../../components/tabs/tabs.component";
import {TabItem} from "../../components/tabs/tab-item";

@Component({
    selector: 'app-home-owner-home-tabs',
    standalone: true,
    imports: [
        TabsComponent
    ],
    templateUrl: './home-owner-home-tabs.component.html',
    styles: ``
})
export class HomeOwnerHomeTabsComponent {
    tabItems: TabItem[] = [
        {label: 'My Homes', icon: 'home', route: './display'},
        {label: 'Notifications', icon: 'notifications', route: './notifications'},
    ]
}
