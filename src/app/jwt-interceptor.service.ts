import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class JwtInterceptorService implements HttpInterceptor {

  constructor() { }
  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>>
  {
    var CurrentUser ={token:""}
    var currentuserSession=sessionStorage.getItem('currentUser');
    if(currentuserSession!=null)
    {
      CurrentUser=JSON.parse(currentuserSession);
    }
    req=req.clone({
      setHeaders:{
       Authorization:"Bearer " + CurrentUser.token
     }
    })
    return next.handle(req);
  }
}

