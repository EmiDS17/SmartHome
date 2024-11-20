import {Component, OnInit} from '@angular/core';
import {HomeService} from "../../../../../backend/services/home/home.service";
import {HomeDeviceModel} from "../../../../../backend/services/home/models/home-device-model";
import {ActivatedRoute} from "@angular/router";
import {ui} from "beercss";
import {FormControl, FormGroup, Validators, FormsModule, ReactiveFormsModule} from "@angular/forms";
import {HomeDataModel} from "../../../../../backend/services/home/models/home-data-model";

@Component({
    selector: 'app-home-devices',
    templateUrl: './home-devices.component.html',
    styleUrl: `home-devices.component.css`
})
export class HomeDevicesComponent implements OnInit {
    homeDevices: HomeDeviceModel[] | null = [];
    cantColumns: number = 4;
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;
    homeId: string | null = '';
    home: HomeDataModel | null = null;
    actualHardware: HomeDeviceModel | null = null;
    public readonly formFields: any = {
        newName: {
            name: "newName",
            required: "Name is required",
        },
    };
    selectedRoom: string = '';
    newRoomName: string = '';

    form = new FormGroup({
        [this.formFields.newName.name]: new FormControl('', [Validators.required]),
    });

    constructor(private readonly _homeService: HomeService,
                private readonly _activatedRoute: ActivatedRoute) {
    }

    ngOnInit() {
        this._activatedRoute.parent?.params!.subscribe((params) => {
            this.homeId = params['id'];
            this.getDevices();
            this.getHomeData()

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


    openModal(hardware: HomeDeviceModel): void {
        this.actualHardware = hardware;
        ui("#modal")
    }

    closeModal(): void {
        ui("#modal")
        this.form.markAsUntouched();
    }

    openRoomModal(hardware: HomeDeviceModel): void {
        ui("#roomModal")
    }

    closeRoomModal(): void {
        ui("#roomModal")
    }


    public onSubmit(newName: string) {
        console.log(newName);

        this._homeService.changeAlias(this.actualHardware!.hardwareId, newName).subscribe({
            next: (response) => {
                this.getDevices();
            },
            error: (error) => {
            },
        });
    }

    getHomeData() {
        this._homeService.getHome(this.homeId!).subscribe({
            next: (response) => {
                this.home = response as HomeDataModel;
            },
            error: (error) => {
                console.error(error);
            }
        });
    }

    public addToExistingRoom() {
        console.log(this.selectedRoom);
    }

    getRoomName(roomName: string) {
        this.newRoomName = roomName;
    }


    public addToNewRoom() {
        console.log(this.newRoomName);

    }
}