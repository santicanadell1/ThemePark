import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-main-layout',
  imports: [CommonModule, RouterLink, RouterOutlet],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.css'
})
export class MainLayoutComponent {
  constructor(
    public authService: AuthService,
    private router: Router
  ) {}

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/']);
  }

  get isAuthenticated(): boolean {
    return this.authService.isAuthenticated();
  }

  get currentUser() {
    return this.authService.currentUser();
  }

  get isAdmin(): boolean {
    const user = this.authService.currentUser();
    if (!user || !user.roles) {
      console.log('No hay usuario o roles:', user);
      return false;
    }

    console.log('Usuario actual:', user.nombre);
    console.log('Roles del usuario:', user.roles);

    // Verificar con case-insensitive por si el backend devuelve en minúsculas
    const hasAdminRole = user.roles.some(role =>
      role.toLowerCase() === 'administradorparque'
    );

    console.log('Es admin?:', hasAdminRole);

    return hasAdminRole;
  }
}
