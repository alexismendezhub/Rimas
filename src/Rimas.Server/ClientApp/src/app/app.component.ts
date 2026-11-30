import { Component, OnInit, ChangeDetectorRef, HostListener, AfterViewChecked, AfterViewInit } from '@angular/core';

import {
  Router, NavigationStart, NavigationCancel, NavigationEnd
} from '@angular/router';

import { Observable, Subject } from 'rxjs';

import { environment } from '../environments/environment';
import { AuthStateModel } from './modules/auth/models/auth-state-model';
import { UserModel } from './modules/auth/models/user.model';
import { AuthService } from './modules/auth/services/auth.service';
import { LoadingService } from './modules/common/services/loading-service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit, AfterViewChecked, AfterViewInit {
  title = 'app';
  good: boolean = false;

  authState$: Observable<AuthStateModel | null | undefined> = Observable.create({});
  loggedIn$: Observable<boolean> = Observable.create(false);
  user$: Observable<UserModel> = Observable.create(new UserModel());
  isAdmin$: Observable<boolean> = Observable.create(false);

  //showLoading$: Observable<boolean> = Observable.create(false);
  showLoading$: boolean = false;

  userActivity: any;

  userInactive: Subject<any> = new Subject();

  constructor(private authService: AuthService,
    private changeDetector: ChangeDetectorRef,
    private router: Router,
    private loadingService: LoadingService) {

    this.authService.init()
      .subscribe(
        () => {
          this.good = true;
          console.log('Startup success');
        },
        error => {
          this.good = true;
          console.warn(error);
        },
        () => {

        }
      );

  }

  ngOnInit() {
    this.authState$ = this.authService.state$;
    this.loggedIn$ = this.authService.loggedIn$;
    this.user$ = this.authService.user$;
 
    this.loggedIn$.subscribe(r => {
      if (!r) {
        this.router.navigate(['/signin']);
      }
    });

  }

  ngAfterViewChecked() {
    this.changeDetector.detectChanges();
  }

  ngAfterViewInit() {
    this.router.events
      .subscribe((event) => {
        if (event instanceof NavigationStart) {
          //this.showLoading$ = Observable.create(true);
          this.showLoading$ = true;
        } else if (
          event instanceof NavigationEnd ||
          event instanceof NavigationCancel
        ) {
          //this.showLoading$ = Observable.create(false);
          this.showLoading$ = false;
        }
      });
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/signin']);
  }

  setTimeout() {
    this.userActivity = setTimeout(() => this.userInactive.next(this.logout()), environment.userSessionDuration);
  }

  @HostListener('window:mousedown:mousemove:keypress:scroll:touchstart') refreshUserState() {
    clearTimeout(this.userActivity);
    this.setTimeout();
  }
}
