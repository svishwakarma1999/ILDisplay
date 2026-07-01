import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from './components/login/login.component';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { AuthService } from './services/auth.service';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CustomDatePipe } from './Pipes/custom-date.pipe';
import { OrderByPipe } from './Pipes/order-by.pipe';
import { AuthGuard } from './gurads/auth.guard';
import { HttpModule } from "@angular/http";
import { HashLocationStrategy, LocationStrategy, PathLocationStrategy } from '@angular/common';
import { RouterModule, ROUTES } from '@angular/router';
import { MAT_SNACK_BAR_DEFAULT_OPTIONS, MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { RequestInterceptor } from './interceptors/request.interceptor';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SsoLoginComponent } from './components/sso-login/sso-login.component';
import { Keepalive, NgIdleKeepaliveModule } from '@ng-idle/keepalive';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { LoginService } from './components/login/login.service';
import { LGDTModule } from './modules/lgdt/lgdt.module';
import { DropdownserviceService } from './services/dropdownservice.service';
// import { LoginTestComponent } from './components/login/loginTest.component';

@NgModule({
  declarations: [
    AppComponent,
     LoginComponent,
    // LoginTestComponent,
    NotFoundComponent,
    SsoLoginComponent,
  ],

  imports: [
    BrowserModule,
    MatSnackBarModule,
    AppRoutingModule,
    MatProgressSpinnerModule,
    NgbModule,
    HttpModule,
    HttpClientModule,
    MatSelectModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatButtonModule,
    MatDatepickerModule,
    NgIdleKeepaliveModule.forRoot(),
    BrowserAnimationsModule,
    FormsModule,
    LGDTModule

  ],
  providers: [
    AuthGuard,
    {provide:HTTP_INTERCEPTORS, useClass:AuthService,multi:true},
    {
      provide:HTTP_INTERCEPTORS,
      useClass:RequestInterceptor,
      multi:true,

    },
    { provide: LocationStrategy, useClass: HashLocationStrategy },
    CustomDatePipe,OrderByPipe,
    {provide: MAT_SNACK_BAR_DEFAULT_OPTIONS, useValue: {
      duration: 3500,
      verticalPosition:"top",
      background:'#fff',
      panelClass:"snackBarClass"}},
      LoginService
    // {provide: LocationStrategy, useClass: HashLocationStrategy }
    ,
    DropdownserviceService

  ],
  bootstrap: [AppComponent],

  schemas: [CUSTOM_ELEMENTS_SCHEMA]

})
export class AppModule { }


