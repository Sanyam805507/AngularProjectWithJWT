import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Login } from './login';
import { map, Observable } from 'rxjs';
import { Router } from '@angular/router';
import{JwtHelperService} from '@auth0/angular-jwt'
@Injectable({
  providedIn: 'root'
})
export class LoginService {
  currentUserName:string="";
  constructor(private httpclient:HttpClient,
    private jwtHelperService:JwtHelperService){}
  checkUser (Login:Login):Observable<any>
  {
    return this.httpclient.post<any>
    ("https://localhost:7128/api/User/Authenticate",Login).pipe(map(user=>{
      if(user)
      {
        this.currentUserName =user.username;
        sessionStorage["currentUser"]=JSON.stringify(user);
        
      }
        return null;
    }));
  }
  public isAuthenticate():boolean
  {
    if (this.jwtHelperService.isTokenExpired())
    {
      return false;
    }
    else
    {
      return true;
    }
  }
}
