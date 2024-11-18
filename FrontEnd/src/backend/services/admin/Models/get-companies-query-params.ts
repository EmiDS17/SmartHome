export interface GetCompaniesQueryParams {
    pageNumber: number;
    pageSize: number;
    companyName?: string;
    ownerFullName?: string;
}