import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { LoginFormComponent } from '../../components/login-form/login-form.component';
import { AuthService } from '../../../../core/services/auth.service';
import { UserLogin } from '../../models/user-login.model';

@Component({
  selector: 'app-login-page',
  imports: [CommonModule, LoginFormComponent],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.css'
})
export class LoginPageComponent {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onLogin(credentials: UserLogin): void {
    this.authService.login(credentials.email, credentials.contraseña);
    
    const subscription = this.authService.currentUser.subscribe((user) => {
      if (user) {
        this.router.navigate(['/profile']);
        subscription();
      }
    });
  }

  get isLoading() {
    return this.authService.isLoading();
  }

  get error() {
    return this.authService.error();
  }
}
