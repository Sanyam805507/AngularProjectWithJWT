import { Component } from '@angular/core';
import { LoginService } from '../login.service';
import { Login } from '../login';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  user :Login = new Login ();
constructor(private LoginService : LoginService,private router:Router){}

LoginClick()
{
  this.LoginService.checkUser(this.user).subscribe(
    (Response)=>{
      this.router.navigateByUrl("/home");
    },
    ()=>{
      alert("wrong User/Password");
      this.user.username="";
      this.user.password="";
    }
  );
}
}
