import { NgModule, Optional, SkipSelf } from '@angular/core';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Title } from '@angular/platform-browser';

import { HttpClient, HttpClientModule } from '@angular/common/http';

import { ToastrModule } from 'ngx-toastr';
import { NotificationService } from './services/notification-service';
import { LoadingComponent } from './components/loading/loading.component';
import { LoadingService } from './services/loading-service';

@NgModule({
  imports: [
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        HttpClientModule,
    RouterModule,
    ToastrModule.forRoot()
  ],
  declarations: [
    LoadingComponent
  ],
  providers: [
    NotificationService,
    LoadingService,
  ],
  exports: [
    LoadingComponent
  ]
})
export class AppCommonModule {
  constructor(@Optional() @SkipSelf() parentModule: AppCommonModule) {
    if (parentModule) {
      throw new Error(
        'AppCommonModule is already loaded. Import it in the AppModule only');
    }
  }
}
