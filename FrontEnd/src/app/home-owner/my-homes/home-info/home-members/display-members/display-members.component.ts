import {Component, Input} from '@angular/core';
import {HomeMemberModel} from "../../../../../../backend/services/home/models/home-member-model";
import {HomeService} from "../../../../../../backend/services/home/home.service";

@Component({
    selector: 'app-display-members',
    templateUrl: './display-members.component.html',
    styleUrl: `display-members.component.css`
})
export class DisplayMembersComponent {
    @Input() users: HomeMemberModel[] | null = null;
    @Input() owner: string | null = null;
    @Input() home: string = "";


    constructor(private readonly _homeService: HomeService) {
    }

    getRows(): HomeMemberModel[][] {

        const rows: HomeMemberModel[][] = [];
        for (let i = 0; i < this.users!.length; i += 2) {
            rows.push(this.users!.slice(i, i + 2));
        }
        return rows;

    }

    receiveNotification(userId: string) {
        this._homeService.receiveNotification(this.home, userId).subscribe({
            next: (response: any) => {
                console.log(response);
            },
            error: (error: any) => {
                console.log(error);
            },
        });
    }
}
