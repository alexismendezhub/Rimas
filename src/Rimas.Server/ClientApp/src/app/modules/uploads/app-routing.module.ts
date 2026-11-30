import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';

import { UploadComponent } from './components/upload/upload.component';
import { UploadMappingsComponent } from './components/upload-mappings/upload-mappings.component';
import { UploadStatusComponent } from './components/upload-status/upload-status.component';
import { ActiveUploadsComponent } from './components/active-uploads/active-uploads.component';
import { UploadsComponent } from './components/uploads/uploads.component';
import { AuthGuard } from '../auth/infrastructure/auth-guard.service';

const routes: Routes = [
  { path: '', redirectTo: '/', pathMatch: 'full' },
  // { path: '**', redirectTo: '/' },
  { path: 'upload', component: UploadComponent, canActivate: [AuthGuard] },
  { path: 'uploadmappings/:detailsId', component: UploadMappingsComponent, canActivate: [AuthGuard] },
  { path: 'uploadmappings', component: UploadMappingsComponent, canActivate: [AuthGuard] },
  { path: 'uploadstatus/:detailsId', component: UploadStatusComponent, canActivate: [AuthGuard] },
  { path: 'activeuploads', component: ActiveUploadsComponent, canActivate: [AuthGuard] },
  { path: 'uploads', component: UploadsComponent, canActivate: [AuthGuard] },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
