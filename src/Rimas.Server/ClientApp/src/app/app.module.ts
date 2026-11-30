import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { RouterModule } from '@angular/router';

import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { AppUploadsModule } from './modules/uploads/app-uploads.module';
import { AppPlatformsModule } from './modules/platforms/app-platforms.module';
import { AppAuthModule } from './modules/auth/app-auth.module';
import { AppCommonModule } from './modules/common/app-common.module';
import { AppNoReferenceModule } from './modules/no-reference/app-no-reference.module';

@NgModule({
  declarations: [
    AppComponent,
  ],
  imports: [
    BrowserModule.withServerTransition({ appId: 'ng-cli-universal' }),
    HttpClientModule,
    FormsModule,
    AppAuthModule,
    RouterModule.forRoot([
    ]),
    BrowserAnimationsModule,
    AppUploadsModule,
    AppPlatformsModule,
    AppNoReferenceModule,
    AppCommonModule
  ],
  providers: [
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
