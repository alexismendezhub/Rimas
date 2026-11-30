import { Inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {catchError, map} from 'rxjs/operators';

import { HttpClient, HttpParams, HttpHeaders, HttpErrorResponse } from '@angular/common/http';

import { environment } from '../../../../environments/environment';

import { NoReferenceModel } from '../models/no-reference-model';
import { ResponseModel } from '../../common/models/response.model';
import { throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class NoReferenceService {
  api: string = 'api/no-reference';
  baseApiUrl: string = this.baseUrl + environment.baseApiUrl;

  constructor(private http: HttpClient, @Inject('BASE_URL') private baseUrl: string) {}

  public getAll(): Observable<ResponseModel> {
    return this.http.get<ResponseModel>(
            `${this.baseApiUrl}${this.api}/getall`);
  }

  handleError(error: HttpErrorResponse) {
    return throwError(error);
  }
}

