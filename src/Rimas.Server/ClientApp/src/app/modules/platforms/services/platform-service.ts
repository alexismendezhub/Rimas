import { Inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {catchError, map} from 'rxjs/operators';

import { HttpClient, HttpParams, HttpHeaders, HttpErrorResponse } from '@angular/common/http';

import { environment } from '../../../../environments/environment';

import { PlatformModel } from '../models/platform-model';
import { ResponseModel } from '../../common/models/response.model';
import { throwError } from 'rxjs';
import { PlatformMappingModel } from '../models/platform-mapping-model';

@Injectable({
  providedIn: 'root'
})
export class PlatformService {
  api: string = 'api/platforms';
  baseApiUrl: string = this.baseUrl + environment.baseApiUrl;

  constructor(private http: HttpClient, @Inject('BASE_URL') private baseUrl: string) {}

    public getById(id: string): Observable<ResponseModel> {
        return this.http.get<ResponseModel>(
            `${this.baseApiUrl}${this.api}/getById/${id}`);
  }

  public save(r: PlatformModel): Observable<ResponseModel> {
        if (r.id == null || r.id === '') {
            return this.create(r);
    } else {
            return this.update(r);
    }
  }

  public create(
    r: PlatformModel
  ): Observable<ResponseModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

      return this.http.post<ResponseModel>(
          `${this.baseApiUrl}${this.api}/create`,
          r,
      httpOptions
      ).pipe(catchError(this.handleError));
  }

  public update(
    r: PlatformModel
  ): Observable<ResponseModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };
      return this.http.put<ResponseModel>(
          `${this.baseApiUrl}${this.api}/update/${r.id}`,
          r,
      httpOptions
      ).pipe(catchError(this.handleError));
  }

  public delete(
    r: PlatformModel
  ): Observable<ResponseModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };
    return this.http.delete<ResponseModel>(
      `${this.baseApiUrl}${this.api}/delete/${r.id}`,
      httpOptions
    );
  }

handleError(error: HttpErrorResponse) {
  return throwError(error);
}
  public getAll(): Observable<ResponseModel> {
    return this.http.get<ResponseModel>(
            `${this.baseApiUrl}${this.api}/getall`);
  }

  public getMappings(id: string): Observable<ResponseModel> {
    return this.http.get<ResponseModel>(
      `${this.baseApiUrl}${this.api}/getMappings/${id}`);
  }

  public getMappingById(id: string): Observable<ResponseModel> {
    return this.http.get<ResponseModel>(
      `${this.baseApiUrl}${this.api}/getMappingById/${id}`);
  }

  public saveMapping(r: PlatformMappingModel): Observable<ResponseModel> {
    if (r.id == null || r.id === '') {
      return this.createMapping(r);
    } else {
      return this.updateMapping(r);
    }
  }

  public createMapping(
    r: PlatformMappingModel
  ): Observable<ResponseModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<ResponseModel>(
      `${this.baseApiUrl}${this.api}/createMapping`,
      r,
      httpOptions
    ).pipe(catchError(this.handleError));
  }

  public updateMapping(
    r: PlatformMappingModel
  ): Observable<ResponseModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };
    return this.http.put<ResponseModel>(
      `${this.baseApiUrl}${this.api}/updateMapping/${r.id}`,
      r,
      httpOptions
    ).pipe(catchError(this.handleError));
  }

  public deleteMapping(
    r: PlatformMappingModel
  ): Observable<Object> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };
    return this.http.delete(
      `${this.baseApiUrl}${this.api}/deleteMapping/${r.id}`,
      httpOptions
    );
  }

}

