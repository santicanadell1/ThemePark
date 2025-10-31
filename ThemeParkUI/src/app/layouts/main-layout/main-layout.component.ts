import { Component, signal } from '@angular/core';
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
  menuOpen = signal(false);
  profileMenuOpen = signal(false);

  constructor(
    public authService: AuthService,
    private router: Router
  ) {}

  toggleMenu(): void {
    this.menuOpen.set(!this.menuOpen());
    this.profileMenuOpen.set(false);
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }

  toggleProfileMenu(): void {
    this.profileMenuOpen.set(!this.profileMenuOpen());
    this.menuOpen.set(false);
  }

  closeProfileMenu(): void {
    this.profileMenuOpen.set(false);
  }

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
      return false;
    }

    const hasAdminRole = user.roles.some(role =>
      role.toLowerCase() === 'administradorparque'
    );

    return hasAdminRole;
  }

  get isOperator(): boolean {
    const user = this.authService.currentUser();
    if (!user || !user.roles) {
      return false;
    }

    const hasOperatorRole = user.roles.some(role =>
      role.toLowerCase() === 'operadoratraccion'
    );

    return hasOperatorRole;
  }

  get isVisitor(): boolean {
    const user = this.authService.currentUser();
    if (!user || !user.roles) {
      return false;
    }

    const hasVisitorRole = user.roles.some(role =>
      role.toLowerCase() === 'visitante'
    );

    return hasVisitorRole;
  }
}
