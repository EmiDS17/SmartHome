import {Component, ElementRef, Input, Renderer2, viewChild} from '@angular/core';
import {CommonModule} from "@angular/common";
import {HomeDeviceModel} from "../../backend/services/home/models/home-device-model";
import ui from "beercss";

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

    getRows(): HomeDeviceModel[][] {

        const rows: HomeDeviceModel[][] = [];
        for (let i = 0; i < this.items!.length; i += this.columns) {
            rows.push(this.items!.slice(i, i + this.columns));
        }
        return rows;

    }
    

    editName(hardwareId: string): void {
        console.log("#"+hardwareId);
        ui("#"+hardwareId);

    }
}
