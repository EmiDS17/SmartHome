export interface CreateOthersModel {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    homeOwner?: boolean | null;
}