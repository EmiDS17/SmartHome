import {Component, OnInit} from '@angular/core';
import {RegisterDeviceService} from "../../../backend/services/devices/register-device.service";
import {FormBuilder, FormGroup, FormControl} from "@angular/forms";

@Component({
    selector: 'app-import-device',
    templateUrl: './import-device.component.html',
    styles: ``
})
export class ImportDeviceComponent implements OnInit {
    public creatingStatus: {
        loading?: true;
        error?: string;
    } | null = null;
    public creatingStatus2: {
        loading?: true;
        error?: string;
    } | null = null;
    importers: string[] | null = null;
    importerFields: string[] | null = null;
    dynamicForm: FormGroup | null = null;
    showForm = false;
    selectedImporter: string | null = null;
    importError: string | null = null;

    constructor(private readonly _registerDeviceService: RegisterDeviceService,
                private fb: FormBuilder) {

    }

    ngOnInit() {
        this.getImporters()
    }

    getImporters() {

        this.creatingStatus = {loading: true};
        this._registerDeviceService.getDeviceImporters().subscribe({

            next: (response) => {
                this.importers = response as string[];
            },
            error: (error) => {
                this.creatingStatus = {error};
            },
        });
    }

    importerSelected(importerName: any) {
        this.selectedImporter = importerName;
        this.creatingStatus2 = {loading: true};
        this.showForm = false;

        this._registerDeviceService.getImporterFields(importerName).subscribe({
            next: (response) => {
                if (response && typeof response === 'object') {
                    // Extraer las claves como un array
                    this.importerFields = Object.keys(response as object);

                    const controls: { [key: string]: FormControl } = {};
                    this.importerFields.forEach((field) => {
                        controls[field] = new FormControl(''); // Inicializar con valor vacío
                    });

                    this.dynamicForm = this.fb.group(controls);
                    this.creatingStatus2 = null;
                    this.showForm = true; // Mostrar el formulario
                } else {
                    console.error('Invalid response format. Expected an object.');
                    this.creatingStatus2 = {error: 'Invalid response format.'};
                }
            },
            error: (error) => {
                console.error('Error fetching importer fields:', error);
                this.creatingStatus2 = {error: error.message};
                this.showForm = false;
            },
        });
    }


    onSubmit() {
        console.log(this.dynamicForm!.value);


        this.creatingStatus = {loading: true};
        this._registerDeviceService.importDevices(this.selectedImporter!, this.dynamicForm!.value).subscribe({

            next: (response) => {
                ui("#success", 3000);

            },
            error: (error) => {
                this.importError = error
                ui("#error", 3000);

            },
        });
    }


}
