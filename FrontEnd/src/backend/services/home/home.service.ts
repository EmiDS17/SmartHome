import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { HomeApiRepositoryService} from "../../repositories/home-api-repository-service";
import {HomeCreateModel} from "./models/home-create-model";
import {HomeDataModel} from "./models/home-data-model";

@Injectable({
    providedIn: 'root'
    })
export class HomeService {
    
    constructor(private readonly _repository: HomeApiRepositoryService) {}

    public createHome(
        args: HomeCreateModel
    ): Observable<HomeDataModel> {
        return this._repository
            .createHome(args)
    }

    
}