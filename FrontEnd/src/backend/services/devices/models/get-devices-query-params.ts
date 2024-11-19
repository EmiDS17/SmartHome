export interface GetDevicesQueryParams {
    page: number;
    pageSize: number;
    name?: string;
    model?: string;
    companyName?: string;
    deviceType?: string;
}