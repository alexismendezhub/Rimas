import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Inject, Injectable } from '@angular/core';

import { ToastrService } from 'ngx-toastr';
import { Observable } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';
import { SelectListItemModel } from '../../common/models/select-list-item-model';
import { UploadDetailsModel } from '../models/upload-details-model';
import { UploadModel } from '../models/upload-model';
import { throwError } from 'rxjs';
import { UploadStatusModel } from '../models/upload-status-model';
import { ImportDetailsModel } from '../models/import-details-model';

@Injectable({
  providedIn: 'root'
})
export class UploadsService {
  api: string = 'api/uploads';
  baseApiUrl: string = this.baseUrl + environment.baseApiUrl;

  constructor(private http: HttpClient, @Inject('BASE_URL') private baseUrl: string) { }

  public getPlatformsAsSelectListItems(): Observable<SelectListItemModel[]> {
    return this.http.get<SelectListItemModel[]>(
      `${this.baseApiUrl}${this.api}/getplatforms`);
  }

  public getDetails(id: string): Observable<UploadDetailsModel> {
    id = id ?? "";
    return this.http.get<UploadDetailsModel>(
      `${this.baseApiUrl}${this.api}/getdetails/${id}`);
  }

  public getStatus(id: string): Observable<UploadStatusModel> {
    return this.http.get<UploadStatusModel>(
      `${this.baseApiUrl}${this.api}/getstatus/${id}`);
  }

  public getActiveUploads(): Observable<ImportDetailsModel[]> {
    return this.http.get<ImportDetailsModel[]>(
      `${this.baseApiUrl}${this.api}/getActiveUploads`);
  }

  public updateDetails(
    r: UploadDetailsModel
  ): Observable<void> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<void>(
      `${this.baseApiUrl}${this.api}/updateDetails`,
      r,
      httpOptions
    ).pipe(catchError(this.handleError));
  }

  public processCsv(
    r: UploadModel
  ): Observable<void> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<void>(
      `${this.baseApiUrl}${this.api}/processCsv`,
      r,
      httpOptions
    ).pipe(catchError(this.handleError));
  }

  public delete(
    r: ImportDetailsModel
  ): Observable<Object> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };
    return this.http.delete(
      `${this.baseApiUrl}${this.api}/delete/${r.id}`,
      httpOptions
    );
  }

  handleError(error: HttpErrorResponse) {
    return throwError(error);
  }
}
