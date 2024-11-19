import { DeviceInfoResponse } from "./device-info-response";

export interface GetDevicesResponse {
    totalRecords: number;
    pageNumber: number;
    pageSize: number;
    records: DeviceInfoResponse[];
    totalPages: number;
}