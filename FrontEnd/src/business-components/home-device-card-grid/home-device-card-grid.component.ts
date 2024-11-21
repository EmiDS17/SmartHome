import {Component, ElementRef, EventEmitter, Input, Output, Renderer2, viewChild} from '@angular/core';
import {CommonModule} from "@angular/common";
import {HomeDeviceModel} from "../../backend/services/home/models/home-device-model";
import ui from "beercss";
import {HomeDataModel} from "../../backend/services/home/models/home-data-model";

@Component({
    selector: 'app-home-device-card-grid',
    standalone: true,
    imports: [
        CommonModule
    ],
    templateUrl: './home-device-card-grid.component.html',
    styleUrl: `./home-device-card-grid.component.css`
})
export class HomeDeviceCardGridComponent {
    @Input() items!: HomeDeviceModel[] | null;
    @Input() columns: number = 3;
    @Output() editNameEvent: EventEmitter<HomeDeviceModel> = new EventEmitter<HomeDeviceModel>();
    @Output() addToRoomEvent: EventEmitter<HomeDeviceModel> = new EventEmitter<HomeDeviceModel>();
    getRows(): HomeDeviceModel[][] {

        const rows: HomeDeviceModel[][] = [];
        for (let i = 0; i < this.items!.length; i += this.columns) {
            rows.push(this.items!.slice(i, i + this.columns));
        }
        return rows;

    }

    editName(hardware: HomeDeviceModel): void {
        this.editNameEvent.emit(hardware);
    }
    
    changeRoom(hardware: HomeDeviceModel): void {
        this.addToRoomEvent.emit(hardware);
    }

    protected readonly String = String;
}
