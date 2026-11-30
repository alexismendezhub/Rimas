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
import { PlatformComponent } from './components/platform/platform.component';
import { PlatformsListComponent } from './components/platforms-list/platforms-list.component';
import { PlatformService } from './services/platform-service';
import { AppCommonModule } from '../common/app-common.module';
import { PlatformMappingComponent } from './components/platform-mapping/platform-mapping.component';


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
    MatCheckboxModule,
    AppCommonModule
  ],
  declarations: [
    PlatformComponent,
    PlatformsListComponent,
    PlatformMappingComponent,
  ],
  providers: [
    PlatformService,
  ],
  exports: [
    PlatformComponent,
    PlatformsListComponent,
    PlatformMappingComponent,
  ]
})
export class AppPlatformsModule {
  constructor(@Optional() @SkipSelf() parentModule: AppPlatformsModule) {
    if (parentModule) {
      throw new Error(
        'AppPlatformsModule is already loaded. Import it in the AppModule only');
    }
  }
}
