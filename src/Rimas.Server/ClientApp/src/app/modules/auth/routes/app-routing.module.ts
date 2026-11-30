import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';

import { AuthGuard } from '../infrastructure/auth-guard.service';

import { UserComponent } from '../components/user/user.component';
import { SignInComponent } from '../components/sign-in/sign-in.component';
import { UserProfileComponent } from '../components/user-profile/user-profile.component';
import { UsersListComponent } from '../components/users-list/users-list.component';
import { HomeComponent } from '../components/home/home.component';
import { RegisterComponent } from '../components/register/register.component';

const routes: Routes = [
  //{ path: '', redirectTo: '/', pathMatch: 'full' },
  { path: '', component: HomeComponent, pathMatch: 'full' },
    // { path: '**', redirectTo: '/' },
  { path: 'users', component: UsersListComponent, canActivate: [AuthGuard] },
  { path: 'edituser/:id', component: UserComponent, canActivate: [AuthGuard] },
  { path: 'createuser', component: UserComponent, canActivate: [AuthGuard] },
  { path: 'myprofile/:id', component: UserProfileComponent, canActivate: [AuthGuard] },

  { path: 'signin', component: SignInComponent },
  { path: 'register', component: RegisterComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { relativeLinkResolution: 'legacy' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
