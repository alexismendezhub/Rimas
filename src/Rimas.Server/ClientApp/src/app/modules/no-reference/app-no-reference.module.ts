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
import { AppCommonModule } from '../common/app-common.module';
import { NoReferenceComponent } from './components/no-reference/no-reference.component';
import { NoReferenceService } from './services/no-reference-service';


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
    NoReferenceComponent,
  ],
  providers: [
    NoReferenceService,
  ],
  exports: [
    NoReferenceComponent,
  ]
})
export class AppNoReferenceModule {
  constructor(@Optional() @SkipSelf() parentModule: AppNoReferenceModule) {
    if (parentModule) {
      throw new Error(
        'AppNoReferenceModule is already loaded. Import it in the AppModule only');
    }
  }
}
