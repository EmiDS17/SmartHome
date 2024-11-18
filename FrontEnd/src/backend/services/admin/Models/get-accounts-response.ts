import { AccountInfoResponse } from "./account-info-response";

export interface GetAccountsResponse {
    totalRecords: number;
    pageNumber: number;
    pageSize: number;
    records: AccountInfoResponse[];
    totalPages: number;
}
    