import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const currentUser = authService.currentUser();

  // Verificar si el usuario está autenticado
  if (!currentUser) {
    router.navigate(['/login']);
    return false;
  }

  // Verificar si el usuario tiene el rol de Admin
  const isAdmin = currentUser.roles && currentUser.roles.some(role =>
    role.toLowerCase() === 'administradorparque'
  );

  if (!isAdmin) {
    router.navigate(['/']);
    return false;
  }

  return true;
};
