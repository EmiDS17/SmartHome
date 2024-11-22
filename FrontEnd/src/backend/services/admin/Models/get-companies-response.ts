import { CompanyInfoResponse } from "./company-info-response";

export interface GetCompaniesResponse {
    totalRecords: number;
    pageNumber: number;
    pageSize: number;
    records: CompanyInfoResponse[];
    totalPages: number;
}