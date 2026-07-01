import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { environment } from 'src/environments/environment';
@Injectable({
  providedIn: 'root'
})
export class LoginService {

  // api_baseURL: any = 'http://10.101.0.136:85/api/'
  constructor(private http: HttpClient, private router: Router) {

  }

 

}
