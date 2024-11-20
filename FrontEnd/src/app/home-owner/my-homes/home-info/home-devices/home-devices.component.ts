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

        this.creatingStatus = {loading: true};
        this._homeService.getHomeDevices(this.homeId!).subscribe({

            next: (response) => {
                this.homeDevices = response;
                this.creatingStatus = null;
            },
            error: (error) => {
                this.creatingStatus = {error};
            },
        });


    }


}