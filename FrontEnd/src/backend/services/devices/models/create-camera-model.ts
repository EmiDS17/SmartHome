export interface CreateCameraModel {
    name: string;
    model: {
        value: string;
    };
    description: string;
    photos: {
        url: string;
    }[];
    supportsMotionDetection: boolean;
    supportsPersonDetection: boolean;
}