import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';

import { PlatformsListComponent } from './components/platforms-list/platforms-list.component';
import { PlatformComponent } from './components/platform/platform.component';
import { AuthGuard } from '../auth/infrastructure/auth-guard.service';
import { PlatformMappingComponent } from './components/platform-mapping/platform-mapping.component';

const routes: Routes = [
  { path: '', redirectTo: '/', pathMatch: 'full' },
  // { path: '**', redirectTo: '/' },
  { path: 'createplatform', component: PlatformComponent, canActivate: [AuthGuard] },
  { path: 'editplatform/:id', component: PlatformComponent, canActivate: [AuthGuard] },
  { path: 'createplatformmapping/:platformId', component: PlatformMappingComponent, canActivate: [AuthGuard] },
  { path: 'editplatformmapping/:id/:platformId', component: PlatformMappingComponent, canActivate: [AuthGuard] },
  { path: 'platforms', component: PlatformsListComponent, canActivate: [AuthGuard] },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
