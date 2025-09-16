import { Component } from '@angular/core';
import { LoginService } from './login.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'AngularProjectWithJWT';
  constructor(public LoginService :LoginService,private router :Router){}

  logOut()
  {
    sessionStorage.clear();
    this.LoginService.currentUserName="";
    this.router.navigateByUrl("/Login");
  }
}
