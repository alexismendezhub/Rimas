import { environment } from '../../../../environments/environment';
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, Subscription, BehaviorSubject, interval, throwError } from 'rxjs';

import { filter, catchError, map, first, tap, flatMap } from 'rxjs/operators';

import { RefreshGrantModel } from '../models/refresh-grant-model';
import { ProfileModel } from '../models/profile-model';
import { AuthStateModel } from '../models/auth-state-model';
import { AuthTokenModel } from '../models/auth-token-model';
import { RegisterModel } from '../models/register-model';
import { LoginModel } from '../models/login-model';

import jwtDecode from 'jwt-decode';
import { UserModel } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private initalState: AuthStateModel = { profile: null, tokens: null, authReady: false };
  private authReady$ = new BehaviorSubject<boolean>(false);
  private state: BehaviorSubject<AuthStateModel>;
  private refreshSubscription$: Subscription = new Subscription();

  state$: Observable<AuthStateModel | null | undefined>;
  tokens$: Observable<AuthTokenModel | null | undefined>;
  profile$: Observable<ProfileModel | null | undefined>;
  loggedIn$: Observable<boolean>;
  user$: Observable<UserModel> = Observable.create(new UserModel());

  public redirectUrl: string = '';

  public userSubject = new BehaviorSubject<UserModel>(new UserModel());
  public rolesSubject = new BehaviorSubject<string[]>(new Array<string>());

  constructor(
    private http: HttpClient,
  ) {
    this.state = new BehaviorSubject<AuthStateModel>(this.initalState);
    this.state$ = this.state.asObservable();

    this.tokens$ = this.state
      .pipe(filter(state => (state.authReady || false)))
      .pipe(map(state => state.tokens));

    this.profile$ = this.state
      .pipe(filter(state => (state.authReady || false)))
      .pipe(map(state => state.profile));

    this.loggedIn$ = this.tokens$.pipe(map(tokens => !!tokens));
  }

  init(): Observable<AuthTokenModel> {
    return this.startupTokenRefresh()
      .pipe(tap(() => this.scheduleRefresh()));
  }

  register(data: RegisterModel): Observable<Response> {
    return this.http.post<Response>(`${environment.baseApiUrl}account/registerauthclient`, data);
  }

  login(user: LoginModel): Observable<any> {
    return this._login(user)
      .pipe(tap(res => this.scheduleRefresh()));
  }

  logout(): void {
    this.updateState({ profile: null, tokens: null });
    if (this.refreshSubscription$) {
      this.refreshSubscription$.unsubscribe();
    }
    this.removeToken();
    this.redirectUrl = '';
  }

  refreshTokens(): Observable<AuthTokenModel> {
    return this.state.pipe(first())
      .pipe(map(state => {
        return state.tokens;
      }))
      .pipe(flatMap((tokens: AuthTokenModel | null | undefined) => {
        return this._refreshTokens({ access_token: tokens?.access_token || '', refresh_token: tokens?.refresh_token || '' });
      }))
      .pipe(catchError(error => {
        console.log('Session Expired');
        return throwError('Session Expired');
      }))
      ;
  }

  private storeToken(tokens: AuthTokenModel): void {
    const previousTokens = this.retrieveTokens();
    if (previousTokens != null && tokens.refresh_token == null) {
      tokens.refresh_token = previousTokens.refresh_token;
    }

    localStorage.setItem('auth-tokens', JSON.stringify(tokens));
  }

  public retrieveTokens(): AuthTokenModel {
    const tokensString = localStorage.getItem('auth-tokens');
    const tokensModel: AuthTokenModel = tokensString == null ? null : JSON.parse(tokensString);
    return tokensModel;
  }

  private removeToken(): void {
    localStorage.removeItem('auth-tokens');
  }

  private updateState(newState: AuthStateModel): void {
    const previousState = this.state.getValue();
    this.state.next(Object.assign({}, previousState, newState));
  }

  private getTokens(data: RefreshGrantModel | LoginModel, grantType: string): Observable<AuthTokenModel> {
    const httpOptions = {
      headers: new HttpHeaders({ 'Content-Type': 'application/x-www-form-urlencoded' })
    };

    let params = new HttpParams();

    params = params.append('grant_type', grantType);
    params = params.append('scope', 'openid offline_access');

    Object.keys(data)
      .forEach(key => params = params.append(key, data[key]));

    return this.http.post<AuthTokenModel>(`${environment.baseApiUrl}connect/token`, params.toString(), httpOptions)
      .pipe(tap((res: AuthTokenModel) => {
        const tokens: AuthTokenModel = res;
        const now = new Date();
        tokens.expiration_date = new Date(now.getTime() + tokens.expires_in * 1000).getTime().toString();

        const profile: ProfileModel = jwtDecode(tokens.id_token);

        //console.log(JSON.stringify(tokens));
        //console.log(JSON.stringify(profile));

        this.storeToken(tokens);
        this.updateState({ authReady: true, tokens, profile });
        this.getUserInfo();
      }));
  }

  private _login(data: LoginModel): Observable<AuthTokenModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<AuthTokenModel>(`${environment.baseApiUrl}api/auth/login`, data, httpOptions)
      .pipe(tap((res: AuthTokenModel) => {
        const tokens: AuthTokenModel = res;
        const now = new Date();
        tokens.expiration_date = new Date(now.getTime() + tokens.expires_in * 1000).getTime().toString();

        const profile: ProfileModel = jwtDecode(tokens.id_token);

        //console.log(JSON.stringify(tokens));
        //console.log(JSON.stringify(profile));

        this.storeToken(tokens);
        this.updateState({ authReady: true, tokens, profile });
        this.getUserInfo();
      }));
  }

  private _refreshTokens(data: RefreshGrantModel): Observable<AuthTokenModel> {
    const httpOptions = {
      headers: new HttpHeaders({
        'Content-Type': 'application/json; charset=utf-8'
      })
    };

    return this.http.post<AuthTokenModel>(`${environment.baseApiUrl}api/auth/refreshToken`, data, httpOptions)
      .pipe(tap((res: AuthTokenModel) => {
        const tokens: AuthTokenModel = res;
        const now = new Date();
        tokens.expiration_date = new Date(now.getTime() + tokens.expires_in * 1000).getTime().toString();

        const profile: ProfileModel = jwtDecode(tokens.id_token);

        //console.log(JSON.stringify(tokens));
        //console.log(JSON.stringify(profile));

        this.storeToken(tokens);
        this.updateState({ authReady: true, tokens, profile });
        this.getUserInfo();
      }));
  }

  private startupTokenRefresh(): Observable<AuthTokenModel> {
    return Observable.create((o: any) => o.next(this.retrieveTokens()))
      .pipe(flatMap((tokens: AuthTokenModel) => {
        if (!tokens) {
          this.updateState({ authReady: true });
          return throwError('No token in Storage');
        }
        const profile: ProfileModel = jwtDecode(tokens.id_token);
        this.updateState({ tokens, profile });

        if (+tokens.expiration_date > new Date().getTime()) {
          this.updateState({ authReady: true });
        }

        return this.refreshTokens();
      }))
      .pipe(catchError(error => {
        this.logout();
        this.updateState({ authReady: true });
        console.log("startupTokenRefresh: " + JSON.stringify(error));
        return throwError(error);
      }))
      ;
  }

  private scheduleRefresh(): void {
    this.refreshSubscription$ = this.tokens$
      .pipe(first())
      .pipe(flatMap(tokens => {
        return interval((tokens?.expires_in || 0) / 2 * 1000);
      }))
      .pipe(flatMap(() => {
        return this.refreshTokens();
      }))
      .subscribe();
  }

  public getUserInfo(): void {
    if (this.retrieveTokens()) {
      
      const httpOptions = {
        headers: new HttpHeaders({
          'Cache-Control': 'no-cache',
          Pragma: 'no-cache'
        })
      };


      this.http.get<UserModel>(`${environment.baseApiUrl}api/userinfo`, httpOptions)
        .subscribe(
          (u: UserModel) => {
            if (u) {
              this.userSubject.next(u);

              if (u.roles) {
                this.rolesSubject.next(u.roles);
              }

              // propagate
              this.user$ = Observable.create(u);
              this.loggedIn$ = Observable.create(true);

              localStorage.setItem('auth-user', JSON.stringify(u));
            }
            else {
              var millisecondsToWait = 500;

              let that = this;

              setTimeout(function () {
                that.getUserInfo();
              }, millisecondsToWait);
            }
          },
          (error: any) => {
            console.log("getUserInfo: " + JSON.stringify(error));
          });
    }
  }

  public getUser(): Observable<UserModel> {
    return this.userSubject.asObservable();
  }

  public getRoles(): Observable<string[]> {
    return this.rolesSubject.asObservable();
  }

  public getUserId(): string {
    const vm: UserModel = JSON.parse(localStorage.getItem('auth-user') || '');
    return vm.id || '';
  }

}
