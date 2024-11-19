export interface CreateGenericDeviceModel {
    name: string;
    model: {
        value: string;
    };
    description: string;
    photos: string[];
}