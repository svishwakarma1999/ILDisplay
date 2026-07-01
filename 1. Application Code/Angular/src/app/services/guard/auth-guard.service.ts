import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { lastValueFrom } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthGuardService {
  constructor(private router: Router, private http: HttpClient,) {
  }


  // private async refreshingTokens(Token: string | null): Promise<boolean> {
  //   const RefreshToken: string | null = localStorage.getItem("RefreshToken");

  //   if (!Token || !RefreshToken) {
  //     return false;
  //   }

  //   const tokenModel = JSON.stringify({ accessToken: Token, RefreshToken: RefreshToken });

  //   let isRefreshSuccess: boolean;
  //   try {

  //     const response = await lastValueFrom(this.http.post(this.api_baseURL + "Account/Authenticate", tokenModel));
  //     const newToken = (<any>response).accessToken;
  //     const newRefreshToken = (<any>response).RefreshToken;
  //     localStorage.setItem("accessToken", newToken);
  //     localStorage.setItem("RefreshToken", newRefreshToken);
  //     isRefreshSuccess = true;
  //   }
  //   catch (ex) {
  //     isRefreshSuccess = false;
  //   }
  //   return isRefreshSuccess;
  // }

}


