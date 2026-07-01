import { BehaviorSubject, from, lastValueFrom, Observable, of, throwError } from 'rxjs';
import { catchError, map, switchMap, tap } from 'rxjs/operators';
import { Injectable, Injector, isDevMode } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient, HttpInterceptor, HttpEvent, HttpHandler, HttpRequest, HttpErrorResponse } from '@angular/common/http';
import { User } from '../models/user';
import { environment } from 'src/environments/environment';
import { LoginService } from '../components/login/login.service';

export interface AuthResponseData {
  userId: string;
  Token: string;
  email: string;
  refreshToken: string;
  expiresIn: Date;
  localId: string;
  registered?: boolean;
  RefreshToken:any
}

@Injectable({
  providedIn: 'root',
})
export class AuthService implements HttpInterceptor {

  apiURL = 'http://10.101.0.136:85/api/Account/Authenticate';

  isLoggedIn = false;
  userSub!: BehaviorSubject<User | null>;
  clearTimeout: any;

  private tokenSubject: BehaviorSubject<any>
  public token: Observable<any>
  constructor(private router: Router, private http: HttpClient, private inject: Injector) {

    this.tokenSubject = new BehaviorSubject<any>(localStorage.getItem('access_token'))
    this.token = this.tokenSubject.asObservable()

    // console.log(isDevMode() + '' + this.apiURL);
    // if (isDevMode()) {
    //   this.apiURL = environment.API_URL + 'Account/Authenticate';
    // }
    // else {
    //   this.apiURL = environment.API_URL + 'Account/Authenticate';
    // }
    // console.log(isDevMode() + ' ' + this.apiURL);
  }

  // public get tokenValue(): String {
  //   return this.tokenSubject.value
  // }

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {

    // ---------LG Code commented to be added in request interceptor--------------------------------

    // request = request.clone({ headers: request.headers.set('Content-Type', 'application/json') });
    // let Token: string | null = localStorage.getItem("Token");
    // request = request.clone({ headers: request.headers.set('Authorization', 'Bearer ' + Token) });

    // ---------------------------------------------End----------------------------------------------

    //   let authService = this.inject.get(LoginService);
    //   let authReq = request;
    //   authReq = this.addTokenheader(request, authService.GetToken())
      return next.handle(request).pipe(
        catchError(errorData => {
          if (errorData.status === 401) {
            // authService.Logout();
            return this.handleRefreshToken(request, next)
          }
          return throwError(errorData)
        })
      )
    }

    handleRefreshToken(request: HttpRequest<unknown>, next: HttpHandler) {
      let authService = this.inject.get(LoginService);
      let authReq = request;
      // authReq = this.addTokenheader(request,authService.GetToken());
return next.handle(authReq).pipe(
  catchError(errordata =>{
    if(errordata === 401){
      // authService.Logout()

    }
    return throwError(errordata)
  })
)
      // return authService.generateRefreshToken().pipe(
      //   switchMap((data:any)=>{
      //     authService.saveTokens(data)
      //     return next.handle(this.addTokenheader(request,data.data.Token))
      //   }),
      //   catchError(errorData=>{
      //     // authService.Logout();
      //     console.log(errorData +'myerrr');

      //     return throwError(errorData)

      //   })
      // )
    }


    addTokenheader(request: HttpRequest<unknown>, Token: any) {
      return request.clone({ headers: request.headers.set('Authorization', 'Bearer' + Token) })
    }

    // request = request.clone({ headers: request.headers.set('Content-Type', 'application/json') });
    // let Token: string | null = localStorage.getItem("Token");
    // request = request.clone({ headers: request.headers.set('Authorization', 'Bearer ' + Token) });
    // if (Token) {
    // }
    // return next.handle(request)



  // console.log('interceptor');
  // let tokenid = localStorage.getItem('Token');
  // let jwttoken = req.clone({
  //   setHeaders: {
  //     Authorization: 'bearer ' + tokenid
  //   }
  // });
  // return next.handle(req).pipe(catchError(err => {
  //   if ([401].includes(err.status)) {
  //     return this.refreshToken()
  //   } else {
  //     return next.handle(jwttoken);

  //   }

  // }))


  // private async refreshingTokens(Token: string | null): Promise < boolean > {
  //   debugger
  //   const RefreshToken: string | null = localStorage.getItem("RefreshToken");

  // if (!Token || !RefreshToken) {
  //   return false;
  // }

  // const tokenModel = JSON.stringify({ accessToken: Token, refreshToken: RefreshToken });

  // let isRefreshSuccess: boolean;
  // try {

  //   const response = await lastValueFrom(this.http.post(this.apiURL, tokenModel));
  //   const newToken = (<any>response).accessToken;
  //   const newRefreshToken = (<any>response).RefreshToken;
  //   localStorage.setItem("accessToken", newToken);
  //   localStorage.setItem("RefreshToken", newRefreshToken);
  //   isRefreshSuccess = true;
  // }
  // catch (ex) {
  //   isRefreshSuccess = false;
  // }
  // return isRefreshSuccess;



  // next.handle(req).pipe(catchError((errorData)=> {
  //   if (errorData === 401) {
  //     return this.refreshToken()
  //   })
  // })
  // next.handle(req).pipe(
  //   catchError(error => {
  //     if (error instanceof HttpErrorResponse && error.status === 401 ) {
  //       return this.refreshToken()
  //     } else {
  //       return throwError(error);
  //     }
  //   })
  // );

  isLogged() {
    return localStorage.getItem('Token');
  }

  setToken(token: string): void {
    localStorage.setItem('Token', token);
  }

  getToken(): string | null {
    return localStorage.getItem(window.btoa('CFToken'));
  }

  getRefreshToken() {
    return localStorage.getItem('RefreshToken');
  }

  isAuthenticated():any {
    return this.getToken() !== null;
  }

  saveToken(tokenData: any) {
    localStorage.setItem('Token', tokenData.Token);
    localStorage.setItem('RefreshToken', tokenData.RefreshToken)
  }

  logout() {
    localStorage.clear();
    this.userSub.next(null);
    this.router.navigate(['/auth']);
    localStorage.removeItem('current_userid');
    localStorage.removeItem('userData');
    localStorage.removeItem('token');
    if (this.clearTimeout) {
      clearTimeout(this.clearTimeout);
    }
 }

  // autoLogout(expirationDate: number) {
  //   console.log(expirationDate);
  //   this.clearTimeout = setTimeout(() => {
  //     this.logout();
  //   }, expirationDate);
  // }


  // refreshToken(): Observable<any> {

  //   console.log('refresh_Token');
  //   const RefreshToken = localStorage.getItem('RefreshToken');
  //   return this.http.post<any>(this.apiURL, { RefreshToken: RefreshToken }).pipe(map(res => {
  //     localStorage.setItem('Token', res.Token);
  //     this.tokenSubject.next(res.Token);
  //     console.log(res.RefreshToken);
  //     return res

  //   }))
  // }

  // autoLogin() {
  //   let userData: {
  //     email: string;
  //     _token: string;
  //     expirationDate: string;
  //     localId: string\
  
  //   } = JSON.parse(localStorage.getItem('userData'));
  //   if (!userData) {
  //     return;
  //   }

  //   let user = new User(
  //     userData.email,
  //     userData.localId,
  //     userData._token,
  //     new Date(userData.expirationDate)
  //   );

  //   if (user.token) {
  //     this.userSub.next(user);
  //   }

  //   let date = new Date().getTime();
  //   let expirationDate = new Date(userData.expirationDate).getTime();

  //   this.autoLogout(expirationDate - date);
  // }

  processLogin(usercred: any): Observable<any> {
    let res = this.http.post<AuthResponseData>(this.apiURL, usercred)
      .pipe(
        catchError(this.getErrorHandler), tap(this.handleUser.bind(this))
      );
    return res;
  }

  // generateRefreshToken(){
  //   let input = {
  //     'jwtToken':this.getToken,
  //     'refreshToken': this.getRefreshToken()
  //   }
  //   return this.http.post(this.apiURL + 'Account/Authenticate')
  // }

  private handleUser(response: AuthResponseData) {
    // const expireDate = new Date();
    // expireDate.setSeconds(expireDate.getSeconds() + parseInt(response.expiresIn));

    // const expireDate = new Date(
    //   //new Date().getTime() + +response.expiresIn * 1000
    //   new Date().setSeconds( + response.expiresIn * 1000
    // );

    const user = new User(
      response.userId,
      response.email,
      response.localId,
      response.Token,
      response.expiresIn,
      response.RefreshToken
    );
    //this.userSub.next(user);
    // localStorage.setItem('userData', JSON.stringify(user));
    // this.autoLogout(+response.expiresIn * 100);
  }

  getErrorHandler(errorRes: HttpErrorResponse) {
    let errorMessage = 'An Error Occurred';
    if (!errorRes.error || !errorRes.error.error) {
      return throwError(errorMessage);
    }
    switch (errorRes.error.error.message) {
      case 'EMAIL_EXISTS':
        errorMessage = 'Email Already Exists';
        break;
      case 'EMAIL_NOT_FOUND':
        errorMessage = 'Email Not Found';
        break;
      case 'INVALID_PASSWORD':
        errorMessage = 'Invalid Password';
        break;
    }
    return throwError(errorMessage);
  }


}
