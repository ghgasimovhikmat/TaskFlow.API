import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { LoginRequest } from '../../models/auth.model';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})


export class LoginComponent{
  email = '';
  password='';
  error='';
  loading = false;

  constructor(private auth:AuthService,private router:Router){

  }

  submit():void{
  this.error='';
  this.loading = true;
const request:LoginRequest={email:this.email,password:this.password};


this.auth.login(request).subscribe({
  next: () => this.router.navigate(['/dashboard']),
  error: err => {
    // err.error is the ApiResponse envelope: { success, message, ... }
    this.error = err?.error?.message ?? 'Login failed. Check your credentials.';
    this.loading = false;
  }
});

  }
}
