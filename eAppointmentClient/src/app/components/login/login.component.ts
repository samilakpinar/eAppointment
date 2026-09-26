import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { LoginResponseModel } from 'src/app/models/login-response.model';
import { LoginModel } from 'src/app/models/login.model';
import { HttpService } from 'src/app/services/http.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent implements OnInit {
  login: LoginModel = new LoginModel();

  @ViewChild("password") password: ElementRef<HTMLInputElement> | undefined;

  constructor(private http: HttpService, private router: Router) { }

  ngOnInit(): void {
  }

  onSubmit(form: NgForm){
    if(form.invalid) return;
  }

  showOrHidePassword(){
    if(this.password === undefined) return;

    if(this.password?.nativeElement.type === "password"){
      this.password.nativeElement.type = "text"
    }else{
      this.password.nativeElement.type = "password"

    }
  }

  signIn(form:NgForm){
    if(form.valid){
      this.http.post<LoginResponseModel>("Auth/Login",this.login,(res => {
          localStorage.setItem("token",res.data!.token);
          this.router.navigateByUrl("/");
      })
    
    )
    }

  }

}
