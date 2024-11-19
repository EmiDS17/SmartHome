import {Component, OnInit} from '@angular/core';
import {HomeService} from "../../../../../backend/services/home/home.service";
import {HomeDeviceModel} from "../../../../../backend/services/home/models/home-device-model";
import {ActivatedRoute} from "@angular/router";

@Component({
    selector: 'app-home-devices',
    templateUrl: './home-devices.component.html',
    styles: ``
})
export class HomeDevicesComponent implements OnInit {
    homeDevices: HomeDeviceModel[] | null = [];
    cantColumns: number = 4;
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;
    homeId: string | null = '';
    constructor(private readonly _homeService: HomeService,
                private readonly _activatedRoute: ActivatedRoute) {
    }

    ngOnInit() {
        this._activatedRoute.parent?.params!.subscribe((params) => {
            this.homeId = params['id'];
            this.getDevices()
        });
    }

    private getDevices() {

        // this.creatingStatus = {loading: true};
        // this._homeService.getHomeDevices(this.homeId!).subscribe({
        //
        //     next: (response) => {
        //         this.homeDevices = response;
        //         this.creatingStatus = null;
        //     },
        //     error: (error) => {
        //         this.creatingStatus = {error};
        //     },
        // });
        this.homeDevices = [
            {
                name: "Camera A",
                hardwareId: "HW1234",
                model: "Model X",
                photo: "https://http2.mlstatic.com/D_NQ_NP_2X_787853-MLU71131483530_082023-F.webp",
                alias: "Front Door",
                isConnected: true,
                deviceState: "Active",
            },
            {
                name: "Camera B",
                hardwareId: "HW5678",
                model: "Model Y",
                photo: "https://http2.mlstatic.com/D_NQ_NP_2X_737708-MLU75995534252_052024-F.webp",
                alias: "Backyard",
                isConnected: false,
                deviceState: "Inactive",
            },
            {
                name: "Thermostat 1",
                hardwareId: "HW91011",
                model: "ThermoZ",
                photo: "https://http2.mlstatic.com/D_NQ_NP_2X_710567-MLU74978946520_032024-F.webp",
                alias: "Living Room",
                isConnected: true,
                deviceState: "Active",
            },
            {
                name: "Light Bulb",
                hardwareId: "HW121314",
                model: "LightX",
                photo: "https://http2.mlstatic.com/D_NQ_NP_2X_737708-MLU75995534252_052024-F.webp",
                alias: "Kitchen",
                isConnected: true,
                deviceState: "Active",
            }
        ];    }


}