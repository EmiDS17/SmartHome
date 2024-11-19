import {Component, OnInit} from '@angular/core';
import {ActivatedRoute} from "@angular/router";
import {HomeMemberModel} from "../../../../../backend/services/home/models/home-member-model";
import {HomeService} from "../../../../../backend/services/home/home.service";
import {HomeDataModel} from "../../../../../backend/services/home/models/home-data-model";
import {max} from "rxjs";

@Component({
    selector: 'app-home-members',
    templateUrl: './home-members.component.html',
    styles: ``
})
export class HomeMembersComponent implements OnInit {
    maxMembers: number = 0;
    currentMembers: number = 0;
    homeId: string = '';
    members: HomeMemberModel[] | null = null;
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;
    home: HomeDataModel | null = null;

    constructor(private readonly _activatedRoute: ActivatedRoute,
                private readonly _homeService: HomeService) {
    }

    ngOnInit() {
        this._activatedRoute.parent?.params!.subscribe((params) => {
            this.homeId = params['id'];
            this.getHomeMembers();
            this.getHomeData();
        });
    }

    getHomeMembers() {
        this.creatingStatus = {loading: true};
        this._homeService.getHomeMembers(this.homeId).subscribe({
            next: (response) => {
                this.members = response;
                this.creatingStatus = null;
                console.log(this.members);

            },
            error: (error) => {
                this.creatingStatus = {error};
            },
        });
    }

    getHomeData() {
        this._homeService.getHome(this.homeId).subscribe({
            next: (response) => {
                this.home = response
                this.maxMembers = Number(this.home.numberOfResidents);
                this.currentMembers = this.home.members.length
            },
            error: (error) => {
                console.error(error);
            }
        });
    }

    protected readonly max = max;
}
