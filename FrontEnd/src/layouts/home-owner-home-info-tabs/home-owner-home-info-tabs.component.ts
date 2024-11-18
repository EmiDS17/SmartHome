import {Component} from '@angular/core';
import {TabsComponent} from "../../components/tabs/tabs.component";
import {TabItem} from "../../components/tabs/tab-item";
import ui from "beercss";

@Component({
  selector: 'app-home-owner-home-info-tabs',
  standalone: true,
  imports: [
    TabsComponent
  ],
  templateUrl: './home-owner-home-info-tabs.component.html',
  styles: ``
})
export class HomeOwnerHomeInfoTabsComponent {
    tabItems: TabItem[] = [
    {label: 'Devices', icon: 'home', route: './homeDevices'},
        {label: 'Members', icon: 'people', route: './homeMembers'},
  ]
    
    constructor() {
        ui('mode', 'light');
    }
}
