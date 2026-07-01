import { Injectable } from '@angular/core';
import {HttpEvent, HttpHandler, HttpInterceptor, HttpRequest} from '@angular/common/http';
// import * as FormData1 from 'form-data'
import { Observable } from 'rxjs';
import { RequestServiceService } from '../services/request-service.service';
import { environment } from 'src/environments/environment';
@Injectable()
export class RequestInterceptor implements HttpInterceptor {
  constructor(private http:RequestServiceService) { }
  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    let token = this.http.getUserToken();
    let Applicationtoken = this.http.getToken();
    var clonedRequest
    if(req.url == environment.LOGIN_URL){
       clonedRequest = req.clone({
        headers: req.headers.set('Authorization', 'Bearer ' + Applicationtoken)
      });
    }else{
       clonedRequest = req.clone({
        headers: req.headers.set('Authorization', 'Bearer ' + token)
      });
      if (req.url.includes('/api/some-json-endpoint')) {
        clonedRequest = clonedRequest.clone({
          headers: clonedRequest.headers.set('Content-Type', 'application/json')
        });
      } else if (req.url.includes('/api/some-form-endpoint')) {
        clonedRequest = clonedRequest.clone({
          headers: clonedRequest.headers.set('Content-Type', 'application/x-www-form-urlencoded')
        });
      }
    }

    return next.handle(clonedRequest);
  }

}
