import { NgModule, Optional, SkipSelf } from '@angular/core';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Title } from '@angular/platform-browser';

import { HttpClient, HttpClientModule } from '@angular/common/http';

import { MatFormFieldModule } from '@angular/material/form-field';

import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSortModule } from '@angular/material/sort';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';

import { AppRoutingModule } from './app-routing.module';
import { UploadComponent } from './components/upload/upload.component';
import { UploadsService } from './services/uploads-service';
import { UploadMappingsComponent } from './components/upload-mappings/upload-mappings.component';
import { UploadStatusComponent } from './components/upload-status/upload-status.component';
import { ActiveUploadsComponent } from './components/active-uploads/active-uploads.component';
import { UploadsComponent } from './components/uploads/uploads.component';


@NgModule({
  imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        HttpClientModule,
        RouterModule,
    AppRoutingModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatCardModule,
    MatSortModule,
    MatCheckboxModule
  ],
  declarations: [
    UploadComponent,
    UploadMappingsComponent,
    UploadStatusComponent,
    ActiveUploadsComponent,
    UploadsComponent,
  ],
  providers: [
    UploadsService
  ],
  exports: [
    UploadComponent,
    UploadMappingsComponent,
    UploadStatusComponent,
    ActiveUploadsComponent,
    UploadsComponent,
  ]
})
export class AppUploadsModule {
  constructor(@Optional() @SkipSelf() parentModule: AppUploadsModule) {
    if (parentModule) {
      throw new Error(
        'AppUploadsModule is already loaded. Import it in the AppModule only');
    }
  }
}
