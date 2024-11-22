import {Component, OnInit} from '@angular/core';
import {HomeService} from "../../../../../backend/services/home/home.service";
import {HomeDeviceModel} from "../../../../../backend/services/home/models/home-device-model";
import {ActivatedRoute} from "@angular/router";
import {ui} from "beercss";
import {FormControl, FormGroup, Validators, FormsModule, ReactiveFormsModule} from "@angular/forms";
import {HomeDataModel} from "../../../../../backend/services/home/models/home-data-model";
import {HomeAliasModel} from "../../../../../backend/services/home/models/home-alias-model";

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
    aliasError: string = '';
    roomError: string = '';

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
                ui("#home-device-error")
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
        this.actualHardware = hardware;
        console.log(this.actualHardware)
        ui("#roomModal")
    }

    closeRoomModal(): void {
        ui("#roomModal")
    }


    public onSubmit(newName: string) {
        const newAlias = this.form.get(this.formFields.newName.name)?.value as string;
        console.log(newName);
        const alias: HomeAliasModel = {alias:newAlias};
        this._homeService.changeAlias(this.actualHardware!.hardwareId, alias).subscribe({
            next: (response) => {
                this.getDevices();
                this.closeModal()
                ui("#change-alias-success",3000)
            },
            error: (error) => {
                this.aliasError = error;
                ui("#change-alias-error",3000)
            },
        });
    }

    getHomeData() {
        this._homeService.getHome(this.homeId!).subscribe({
            next: (response) => {
                this.home = response as HomeDataModel;
                console.log(this.home);
            },
            error: (error) => {
                console.error(error);
            }
        });
    }

    public addToExistingRoom() {
        const Id = {Id: this.actualHardware!.hardwareId}
        this._homeService.addToRoom(this.homeId!,Id,this.selectedRoom).subscribe({
            next: (response) => {
                this.closeRoomModal();
                this.getDevices();
                ui("#room-success",3000)
                
            },
            error: (error) => {
                this.roomError = error;
                this.closeRoomModal();
                ui("#room-error",3000)
            }
        });
    }

    getRoomName(roomName: string) {
        this.newRoomName = roomName;
    }
    
    selectRoom(roomName: any) {
        if(roomName.target.value == "null") {
        this.getDevices();
        return
        }
        this.creatingStatus = {loading: true};
        this._homeService.getHomeDevicesByRoom(this.homeId!,roomName.target.value).subscribe({

            next: (response) => {
                this.homeDevices = response;
                this.creatingStatus = null;
            },
            error: (error) => {
                this.creatingStatus = {error};
                ui("#home-device-error")
            },
        });
        
    }


    public addToNewRoom() {
        const Id = {Id: this.actualHardware!.hardwareId}
        this._homeService.addToRoom(this.homeId!,Id,this.newRoomName).subscribe({
            next: (response) => {
                this.getHomeData();
                this.closeRoomModal();
                this.getDevices();
                ui("#room-success",3000)
            },
            error: (error) => {
                this.roomError = error;
                this.closeRoomModal();
                ui("#room-error",3000)
            }
        });

    }
}