import { Component } from '@angular/core';
import { FormControl, FormGroup, Validators } from "@angular/forms";
import { HomeService } from "../../../../../backend/services/home/home.service";
import { HomeCreateModel } from "../../../../../backend/services/home/models/home-create-model";
@Component({
    selector: 'app-home-form',
    templateUrl: './home-form.component.html',
    styles: `div { padding-bottom: 1.5rem; }`
})
export class HomeFormComponent {
    public readonly formFields: any = {
        name: {
            name: "name",
            required: "Name is required",
        },
        addressStreet: {
            name: "addressStreet",
            required: "Street is required",
        },
        addressCity: {
            name: "addressCity",
            required: "City is required",
        },
        addressNumber: {
            name: "addressNumber",
            required: "Number is required",
        },
        latitude: {
            name: "latitude",
            required: "Latitude is required",
        },
        longitude: {
            name: "longitude",
            required: "Longitude is required",
        },
        numberOfResidents: {
            name: "numberOfResidents",
            required: "Number of residents is required",
        },
    };

    form = new FormGroup({
        [this.formFields.name.name]: new FormControl('', [Validators.required]),
        [this.formFields.addressStreet.name]: new FormControl('', [Validators.required]),
        [this.formFields.addressNumber.name]: new FormControl('', [Validators.required]),
        [this.formFields.latitude.name]: new FormControl('', [Validators.required]),
        [this.formFields.longitude.name]: new FormControl('', [Validators.required]),
        [this.formFields.numberOfResidents.name]: new FormControl('', [Validators.required]),
    });

    creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;

    constructor(private readonly _homeService: HomeService) {
    }

    public onSubmit(values: HomeCreateModel) {
        console.log(values);
        this.creatingStatus = { loading: true };

        this._homeService.createHome(values).subscribe({
            next: (response) => {
                this.creatingStatus = null;
                ui("#success");
            },
            error: (error) => {
                this.creatingStatus = { error };
                ui("#error");
            },
        });

    }


}
