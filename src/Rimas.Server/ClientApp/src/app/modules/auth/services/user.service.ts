import { Injectable } from '@angular/core';

import { Observable } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';

import { HttpClient, HttpParams, HttpHeaders, HttpErrorResponse } from '@angular/common/http';

import { environment } from '../../../../environments/environment';

import { UserModel } from '../models/user.model';
import { UserResponseModel } from '../models/user-response.model';
import { ResponseModel } from '../../common/models/response.model';
import { throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  api = 'api/user';

  constructor(private http: HttpClient) { }

    public getById(userId: string): Observable<ResponseModel> {
        const url = `${environment.baseApiUrl}${this.api}/getuserById/${userId}`;

        return this.http.get<ResponseModel>(url);
    }

    public getUserAdminById(userId: string): Observable<ResponseModel> {
        const url = `${environment.baseApiUrl}${this.api}/getuserById/${userId}`;

        return this.http.get<ResponseModel>(url);
    }

  public  getAll(): Observable<UserModel[]>  {
    const url = `${environment.baseApiUrl}${this.api}/getallusers`;

    return  this.http.get<UserModel[]>(url);
  }

  public register(user: UserModel): Observable<ResponseModel> {
    const url = `${environment.baseApiUrl}api/auth/register`;
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };
    console.log(JSON.stringify(user));
    return this.http.post<ResponseModel>(url, user, httpOptions).pipe(catchError(this.handleError));
  }

    public create(user: UserModel): Observable<ResponseModel> {
      const url = `${environment.baseApiUrl}${this.api}/create`;
      const httpOptions = {
        headers: new HttpHeaders({
          'Content-Type': 'application/json; charset=utf-8'
        })
      };
      console.log(JSON.stringify(user));
      return this.http.post<ResponseModel>(url, user, httpOptions);
    }

  public update(user: UserModel): Observable<ResponseModel> {
      const url = `${environment.baseApiUrl}${this.api}/update`;
      const httpOptions = {
        headers: new HttpHeaders({
          'Content-Type': 'application/json; charset=utf-8'
        })
      };

    return this.http.post<ResponseModel>(url, user, httpOptions);
    }

  public updateProfile(user: UserModel): Observable<ResponseModel> {
    const url = `${environment.baseApiUrl}${this.api}/updateProfile`;
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<ResponseModel>(url, user, httpOptions);
  }

    public delete(user: UserModel): Observable<boolean> {
        const url = `${environment.baseApiUrl}${this.api}/delete?id=${user.id}`;
        const httpOptions = {
            headers: new HttpHeaders({
                'Content-Type': 'application/json; charset=utf-8'
            })
        };

        return this.http.post<boolean>(url, null, httpOptions);
    }

  public changePassword(id: string, existingPassword: string, newPassword: string, confirmPassword: string): Observable<ResponseModel> {
      const url = `${environment.baseApiUrl}${this.api}/changePassword`;
      const httpOptions = {
        headers: new HttpHeaders({
          'Content-Type': 'application/json; charset=utf-8'
        })
      };

    return this.http.post<ResponseModel>(url, { id: id, existingPassword: existingPassword, password: newPassword, confirmPassword: confirmPassword }, httpOptions);
    }

  public resetPassword(id: string, existingPassword: string, newPassword: string, confirmPassword: string): Observable<ResponseModel> {
    const url = `${environment.baseApiUrl}${this.api}/resetPassword`;
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<ResponseModel>(url, { id: id, existingPassword: existingPassword, password: newPassword, confirmPassword: confirmPassword }, httpOptions);
  }

/**
 * Handle Http operation that failed.
 * Let the app continue.
 * @param operation - name of the operation that failed
 * @param result - optional value to return as the observable result
 */
//private handleError<T> (operation = 'operation', result?: T) {
//  return (error: any): Observable<T> => {

//    // TODO: send the error to remote logging infrastructure
//    console.error(error); // log to console instead

//    // TODO: better job of transforming error for user consumption
//    console.log(`${operation} failed: ${error.message}`);

//    if (result !== null) {
//      // Let the app keep running by returning an empty result.
//      return Observable.create(result as T);
//    }

//    return Observable.create(null);;

//  };
//  }


  handleError(error: HttpErrorResponse) {
    return throwError(error);
  }

}
