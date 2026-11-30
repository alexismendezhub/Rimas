import { Injectable, Injector } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest, HttpResponse, HttpEventType, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { finalize, tap } from 'rxjs/operators';

import { AuthService } from '../services/auth.service';
import { LoadingService } from '../../common/services/loading-service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  requests = 0;

  constructor(
    private injector: Injector,
    private loadingService: LoadingService
  ) { }

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const authService = this.injector.get(AuthService);

    if (authService.retrieveTokens()) {
      request = request.clone({
        setHeaders: {
          Authorization: `Bearer ${authService.retrieveTokens().access_token}`
        },
        withCredentials: true
      });
    }

    if (request.urlWithParams.indexOf('processCsv') < 0) {
      this.requests++;
      this.loadingService.show.emit(true);
    }

    return next.handle(request)
      .pipe(
        tap(
          (event: HttpEvent<any>) => this.getEventMessage(event),
          error => {
            if (request.urlWithParams.indexOf('processCsv') < 0) {
              this.logError(error);
            }
          }
        ),
        finalize(() => {
          console.log(`${request.method}: ${request.urlWithParams}`);
          this.requests--;

          if (request.urlWithParams.indexOf('processCsv') < 0) {
            this.loadingService.show.emit(false);
          }
        })
      );
  }

  private getEventMessage(event: HttpEvent<any>) {
    switch (event.type) {
      case HttpEventType.Sent:
        //this.requests++;
        //this.loadingService.show.emit(true);
        break;
      case HttpEventType.Response:
        //this.requests--;

        //if (this.requests == 0) {
        //  this.loadingService.show.emit(false);

        //}
        break;
      default:
        console.log(event);
    }
  }

  private logError(exception: any) {
    this.loadingService.show.emit(false);
    console.log(exception);
  }

}
