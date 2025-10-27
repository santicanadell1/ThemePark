import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { RegisterFormComponent } from '../../components/register-form/register-form.component';
import { AuthService } from '../../../../core/services/auth.service';
import { UserRegister } from '../../models/user-register.model';

@Component({
  selector: 'app-register-page',
  imports: [CommonModule, RegisterFormComponent],
  templateUrl: './register-page.component.html',
  styleUrl: './register-page.component.css'
})
export class RegisterPageComponent {
  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onRegister(userData: UserRegister): void {
    this.authService.register(userData);
    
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
