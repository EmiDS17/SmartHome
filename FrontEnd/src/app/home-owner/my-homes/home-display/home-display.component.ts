import {Component, OnInit} from '@angular/core';
import {HomeService} from "../../../../backend/services/home/home.service";

@Component({
    selector: 'app-home-display',
    templateUrl: './home-display.component.html',
    styles: ``
})
export class HomeDisplayComponent implements OnInit {
    homeCardList?: { name: string; addressStreet: string ;id:number}[] | null = [];
    cantColumns: number = 4;
    private userHomes: any[] = [];
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;
    

    constructor(private readonly _homeService: HomeService
    ) {
    }

    ngOnInit() {
        this.getUserHomes()
    }

    private getUserHomes() {
        
        this.creatingStatus = {loading: true};
        this._homeService.getUserHomes().subscribe({

            next: (response) => {
                this.userHomes = response;
                this.creatingStatus = null;
                this.homeCardList = this.userHomes.map((home) => {
                    return {
                        name: home.name,
                        addressStreet: home.addressStreet,
                        id: home.id
                    }
                });
            },
            error: (error) => {
                this.creatingStatus = {error};
            },
        });
    }

}
