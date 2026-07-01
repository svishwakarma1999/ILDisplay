import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';
import { RequestServiceService } from '../services/request-service.service';
import { AuthService } from '../services/auth.service';
@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {
  constructor(private common: RequestServiceService, private myRoute: Router, private aouthservice:AuthService) {}
  canActivate(): Observable<boolean> | Promise<boolean> | boolean {
    let auth  = this.aouthservice.isAuthenticated();
    if(auth!=false || auth!==null || auth!==undefined){
      return true;
    }else{
      this.myRoute.navigate(['login']);
      localStorage.clear();
      return false 
    }
  }

}
