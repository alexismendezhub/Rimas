import { NgModule, Optional, SkipSelf } from '@angular/core';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Title } from '@angular/platform-browser';

import { MatFormFieldModule } from '@angular/material/form-field';

import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSortModule } from '@angular/material/sort';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';

import { AuthService } from './services/auth.service';
import { AuthInterceptor } from './infrastructure/auth-interceptor';
import { AuthGuard } from './infrastructure/auth-guard.service';

import { SignInComponent } from './components/sign-in/sign-in.component';
import { UserComponent } from './components/user/user.component';
import { UserChangePasswordComponent } from './components/user-change-password/user-change-password.component';

import { AppRoutingModule } from './routes/app-routing.module';
import { UserProfileComponent } from './components/user-profile/user-profile.component';
import { UsersListComponent } from './components/users-list/users-list.component';
import { UserService } from './services/user.service';
import { NavMenuComponent } from './components/nav-menu/nav-menu.component';
import { HomeComponent } from './components/home/home.component';
import { RegisterComponent } from './components/register/register.component';

@NgModule({
  imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
    RouterModule,
    AppRoutingModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatCardModule,
    MatSortModule,
    MatCheckboxModule,
  ],
  declarations: [
    NavMenuComponent,
    HomeComponent,
    SignInComponent,
    RegisterComponent,
    UserComponent,
    UserChangePasswordComponent,
    UsersListComponent,
      UserProfileComponent,
  ],
  providers: [
    AuthService,
      {
          provide: HTTP_INTERCEPTORS,
          useClass: AuthInterceptor,
          multi: true
      },
      AuthGuard,
      UserService,
  ],
  exports: [
    NavMenuComponent,
    HomeComponent,
    SignInComponent,
    RegisterComponent,
    UserComponent,
    UserChangePasswordComponent,
    UsersListComponent,
      UserProfileComponent,
  ]
})
export class AppAuthModule {
  constructor(@Optional() @SkipSelf() parentModule: AppAuthModule) {
    if (parentModule) {
      throw new Error(
        'AppAuthModule is already loaded. Import it in the AppModule only');
    }
  }
}
