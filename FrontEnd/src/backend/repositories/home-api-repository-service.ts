import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import ApiRepository from './api-repository';
import environments from '../../environments';
import {UserLoggedModel} from "../services/session/models/user-logged-model";
import {HomeDataModel} from "../services/home/models/home-data-model";
import {HomeCreateModel} from "../services/home/models/home-create-model";

@Injectable({
  providedIn: 'root'
})
export class HomeApiRepositoryService extends ApiRepository {
  constructor(http: HttpClient) {
    super(environments.smartHomeApi, 'api', http);
  }


  public createHome(
      args: HomeCreateModel
  ) : Observable<HomeDataModel>
    {
        return this.post(args, 'home/create');
    }
    
    public getHome() : Observable<HomeDataModel[]>
    {
        return this.get('home');
    }
  protected override handleError(error: HttpErrorResponse) {
    console.error(error);
    return super.handleError(error);
  }
}   