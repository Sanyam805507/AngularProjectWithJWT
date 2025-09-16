import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Employee } from './employee';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  constructor(private httpclient:HttpClient) { }
  getEmployee():Observable<any>
  {
    //JWT Token
    // var currentuser ={token:""};
    // var headers =new HttpHeaders();
    // var currentuserSession =sessionStorage.getItem('CurrentUser');
    // if (currentuserSession !=null)
    // {
    //   currentuser =JSON.parse(currentuserSession);
    //   headers=headers.set("Authorization","Bearer " +currentuser.token);
    // }
    return this.httpclient.get<any>("https://localhost:7128/api/Employee");
  }
  saveEmployee(employee:Employee):Observable<any>
  {
    //JWT Token
    // var currentuser ={token:""};
    // var headers =new HttpHeaders();
    // var currentuserSession =sessionStorage.getItem('CurrentUser');
    // if (currentuserSession !=null)
    // {
    //   currentuser =JSON.parse(currentuserSession);
    //   headers=headers.set("Authorization","Bearer " +currentuser.token);
    // }
    return this.httpclient.post<any>("https://localhost:7128/api/Employee",employee);
  }
  updateEmployee(employee:Employee):Observable<any>
  {
    //JWT Token
    // var currentuser ={token:""};
    // var headers =new HttpHeaders();
    // var currentuserSession =sessionStorage.getItem('CurrentUser');
    // if (currentuserSession !=null)
    // {
    //   currentuser =JSON.parse(currentuserSession);
    //   headers=headers.set("Authorization","Bearer " +currentuser.token);
    // }
    return this.httpclient.put<any>("https://localhost:7128/api/Employee",employee);
  }
  deleteEmployee(id:number):Observable<any>
  {
    //JWT Token
    // var currentuser ={token:""};
    // var headers =new HttpHeaders();
    // var currentuserSession =sessionStorage.getItem('CurrentUser');
    // if (currentuserSession !=null)
    // {
    //   currentuser =JSON.parse(currentuserSession);
    //   headers=headers.set("Authorization","Bearer " +currentuser.token);
    // }
    return this.httpclient.delete<any>("https://localhost:7128/api/Employee/" + id);
  }
}
