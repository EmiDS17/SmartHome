import { Component } from '@angular/core';
import { DeviceInfoResponse } from '../../../backend/services/devices/models/device-info-response';
import { Router, ActivatedRoute } from '@angular/router';
import { debounceTime, Subject, takeUntil } from 'rxjs';
import { DeviceCatalogService } from '../../../backend/services/devices/device-catalog.service';
import { GetDevicesQueryParams } from '../../../backend/services/devices/models/get-devices-query-params';
import { DeviceTypeStatus } from './models/device-type-status';
import { HomeDataModel } from "../../../backend/services/home/models/home-data-model";
import { HomeService } from "../../../backend/services/home/home.service";
import { SessionService } from '../../../backend/services/session/session.service';

@Component({
    selector: 'app-catalog-page',
    templateUrl: './catalog-page.component.html',
    styleUrls: ['./catalog-page.component.scss'],
    styles: ``
})
export class CatalogPageComponent {
    alias: string = "";
    userHomes: HomeDataModel[] | null = null;
    selectedDevice: DeviceInfoResponse | null = null;
    selectedHome: string | null = null;

    //#api request status

    deviceTypeStatus: DeviceTypeStatus = {
        loading: true,
        deviceTypes: []
    };

    loadDevicesStatus: {
        loading?: true;
        error?: string;
    } | null = null;

    //#endregion

    currentTotalPages = 1;
    currentDevices: DeviceInfoResponse[] = [];

    //#region query params

    pageNumber: number = 1;
    pageSize: number = 10;
    name?: string;
    model?: string;
    companyName?: string;
    deviceType?: string;

    //#endregion

    //#region input events

    private destroy$ = new Subject<void>();
    private nameInput$ = new Subject<string>();
    private modelInput$ = new Subject<string>();
    private companyNameInput$ = new Subject<string>();
    private deviceTypeInput$ = new Subject<string>();
    private pageSizeInput$ = new Subject<number>();

    //#endregion

    constructor(
        public readonly _sessionService: SessionService,
        private readonly _homeService: HomeService,
        private readonly _devicesService: DeviceCatalogService,
        private readonly _router: Router,
        private readonly _activatedRoute: ActivatedRoute
    ) {
    }

    //#region lifecycle hooks

    ngOnInit(): void {
        this.getUserHomes();
        this._devicesService.getDeviceTypes()
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: (response) => {
                    console.log(response);
                    this.deviceTypeStatus = { deviceTypes: response };
                },
                error: (error) => {
                    this.deviceTypeStatus = { deviceTypes: [], error };
                    ui("#types-error");
                }
            });

        this._activatedRoute.queryParams.subscribe(params => {
            this.pageNumber = +params['page'] || 1;
            this.pageSize = +params['pageSize'] || 10;
            this.name = params['name'] || null;
            this.model = params['model'] || null;
            this.companyName = params['companyName'] || null;
            this.deviceType = params['deviceType'] || null;

            this.loadDevices();
        });

        this.nameInput$
            .pipe(debounceTime(500), takeUntil(this.destroy$))
            .subscribe((value) => {
                this.name = value;
                this.loadDevices();
            });

        this.modelInput$
            .pipe(debounceTime(500), takeUntil(this.destroy$))
            .subscribe((value) => {
                this.model = value;
                this.loadDevices();
            });

        this.companyNameInput$
            .pipe(debounceTime(500), takeUntil(this.destroy$))
            .subscribe((value) => {
                this.companyName = value;
                this.loadDevices();
            });

        this.deviceTypeInput$
            .pipe(debounceTime(500), takeUntil(this.destroy$))
            .subscribe((value) => {
                this.deviceType = value;
                this.loadDevices();
            });

        this.pageSizeInput$
            .pipe(debounceTime(1000), takeUntil(this.destroy$))
            .subscribe((value) => {
                this.pageSize = +value;
                this.loadDevices()
            });
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    //#endregion

    //#region event handlers

    onPageChange(page: number) {
        this.pageNumber = page;
        this.loadDevices();
    }

    onPageSizeChange(pageSize: number) {
        this.pageSizeInput$.next(pageSize);
    }

    onNameChange(name: string) {
        this.nameInput$.next(name);
    }

    onModelChange(model: string) {
        this.modelInput$.next(model);
    }

    onCompanyNameChange(companyName: string) {
        this.companyNameInput$.next(companyName);
    }

    onDeviceTypeChange(deviceType: string) {
        this.deviceTypeInput$.next(deviceType);
    }

    //#endregion

    loadDevices() {
        this.loadDevicesStatus = { loading: true };
        let queryParams = this.updateQueryParams();

        this._devicesService.getDevices(queryParams)
            .subscribe({
                next: (response) => {
                    console.log(response.records);
                    this.loadDevicesStatus = null;
                    this.currentDevices = response.records;
                    this.currentTotalPages = Math.max(response.totalPages, 1);
                },
                error: (error) => {
                    this.loadDevicesStatus = { error };
                    ui("#error");
                }
            });
    }

    updateQueryParams(): GetDevicesQueryParams {
        let params: GetDevicesQueryParams = {
            page: this.pageNumber,
            pageSize: this.pageSize,
            name: this.name,
            model: this.model,
            companyName: this.companyName,
            deviceType: this.deviceType
        };

        this._router.navigate([], {
            relativeTo: this._activatedRoute,
            queryParams: params,
            queryParamsHandling: 'merge'
        });

        return params;
    }

    //#region home features

    openHomeModal(device: DeviceInfoResponse) {
        this.selectedDevice = device;
        ui("#modal")
        console.log(device);
    }

    getUserHomes() {
        this._homeService.getUserHomes().subscribe({
            next: (response) => {
                this.userHomes = response;
                console.log("casas");
                console.log(response);
            },
            error: (error) => {
            },
        });
    }

    closeModal() {
        ui("#modal");
        this.selectedDevice = null;
    }

    addDeviceToHome() {
        console.log(this.selectedHome!);
        console.log(this.selectedDevice!.id);
        console.log(this.alias);
        this._homeService.addDevice(this.selectedHome!, this.selectedDevice!.id, this.alias)
            .subscribe({
                next: (response) => {
                    console.log(response);
                    this.closeModal();
                    ui("#success", 2000);
                },
                error: (error) => {
                    console.log(error);
                }
            });
    }

    //#endregion
}
