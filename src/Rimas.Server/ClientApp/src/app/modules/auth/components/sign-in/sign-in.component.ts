import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

import * as jQuery from 'jquery';
import { map, catchError, first, tap } from 'rxjs/operators';
import { AuthStateModel } from '../../models/auth-state-model';
import { Observable, of, throwError } from 'rxjs';

const $: any = jQuery;

@Component({
    selector: 'app-sign-in',
    templateUrl: './sign-in.component.html',
    styleUrls: ['./sign-in.component.scss']
})
export class SignInComponent implements OnInit {
  loginForm: FormGroup = new FormGroup({});
    response: any;
  showInvalidCredentials = false;

  searchModeOption: string = "contains";
  searchExprOption: any = "Name";
  searchTimeoutOption: number = 200;
  minSearchLengthOption: number = 0;

    constructor(
        private formBuilder: FormBuilder,
        private authService: AuthService,
      private router: Router,
    ) {

    }

    ngOnInit(): void {
        this.loginForm = this.formBuilder.group({
          username: ['', [Validators.required]],
          password: ['', [Validators.required]],
        });
    }

    onSubmit() {

        this.authService.login(this.loginForm.value)
            .pipe(
                map(r => {
                    let authState: AuthStateModel | null | undefined;

                    this.authService.state$
                      .pipe(map((state: AuthStateModel | null | undefined) => {
                            authState = state;
                        }))
                        .subscribe();

                  if (authState && authState.authReady && r) {
                        this.ngOnInit();
                        this.response = r;
                        this.router.navigate(['/']);
                    }
                    else {
                        this.showInvalidCredentials = true;
                    }
                })
                , catchError(err => {
                    this.showInvalidCredentials = true;
                    return throwError(err);
                })
            )
            .subscribe(r => r, error => { this.showInvalidCredentials = true; });

        //.subscribe(authenticated => {
        //    if (authenticated) {
        //        this.ngOnInit();
        //    }
        //    else {
        //        this.showInvalidCredentials = true;
        //    }
        //});

        //this.authService.login(this.loginForm.value)
        //    .subscribe(() => {
        //      console.log('Successfully loggedin');
        //        this.ngOnInit();
        //        this.response = 'Successfully loggedin';
        //        this.router.navigate(['/']);
        //    },
        //        error => {
        //            this.showInvalidCredentials = true;
        //            //$('.alert').alert('close');
        //            //$(".invalid-credentials").show();
        //      this.response = error;
        //    });

        //this.authService.login(this.loginForm.value)
        //  .subscribe(() => {
        //    this.ngOnInit();
        //    this.response = 'Successfully loggedin';
        //    this.router.navigate(['/']);
        //  },
        //  error => {
        //    this.showInvalidCredentials = true;
        //    this.response = error;
        //  });

    }

    closeInvalidCredentialsAlert() {
        this.showInvalidCredentials = false;
        //$(".invalid-credentials").alert("close");
  }

}
