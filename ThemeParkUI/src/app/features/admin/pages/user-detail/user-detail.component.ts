import { Component, OnInit, signal, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AdminService } from '../../services/admin.service';
import { UserList } from '../../models/user-list.model';
import { Subscription } from 'rxjs';
import { EditUserRolesComponent } from '../../components/edit-user-roles/edit-user-roles.component';
import { AuthService } from '../../../../core/services/auth.service';
import { StorageService } from '../../../../core/services/storage.service';
import { UserCacheService } from '../../services/user-cache.service';

@Component({
  selector: 'app-user-detail',
  imports: [CommonModule, RouterLink, EditUserRolesComponent],
  templateUrl: './user-detail.component.html',
  styleUrl: './user-detail.component.css'
})
export class UserDetailComponent implements OnInit, OnDestroy {
  user = signal<UserList | null>(null);
  isLoading = signal(false);
  error = signal<string | null>(null);
  isEditingRoles = signal(false);

  private subscriptions = new Subscription();
  private userId: string = '';

  constructor(
    private adminService: AdminService,
    private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService,
    private storageService: StorageService,
    private userCacheService: UserCacheService
  ) {}

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id') || '';
    if (this.userId) {
      this.loadUser();
    } else {
      this.router.navigate(['/admin/users']);
    }
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadUser(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.adminService.getUserById(this.userId).subscribe({
      next: (user) => {
        console.log('Usuario cargado desde backend:', user);
        console.log('Buscando en caché con userId:', this.userId);
        
        // Verificar si hay datos más recientes en caché
        const cachedUser = this.userCacheService.getUpdatedUser(this.userId);
        console.log('Usuario encontrado en caché:', cachedUser);
        
        if (cachedUser) {
          console.log('Aplicando datos cacheados para el usuario:', cachedUser);
          this.user.set(cachedUser);
        } else {
          console.log('No hay caché, usando datos del backend');
          this.user.set(user);
        }
        
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar usuario');
        this.isLoading.set(false);
      }
    });

    this.subscriptions.add(sub);
  }

  onEditRoles(): void {
    this.isEditingRoles.set(true);
  }

  onCancelEdit(): void {
    this.isEditingRoles.set(false);
  }

  onRolesUpdated(updatedUser: UserList): void {
    console.log('Usuario actualizado recibido:', updatedUser);
    
    // Actualizar inmediatamente con los datos recibidos
    this.user.set(updatedUser);
    this.isEditingRoles.set(false);
    
    // Guardar en caché para que la lista de usuarios muestre datos actualizados
    this.userCacheService.updateUser(updatedUser);
    
    // Si el usuario actualizado es el usuario logueado, actualizar también AuthService
    const currentAuthUser = this.authService.currentUser();
    if (currentAuthUser && currentAuthUser.id === updatedUser.id) {
      console.log('Actualizando usuario logueado con nivel de membresía:', updatedUser.nivelMembresia);
      const updatedAuthUser = {
        ...currentAuthUser,
        roles: updatedUser.roles,
        nivelMembresia: updatedUser.nivelMembresia
      };
      this.authService.currentUser.set(updatedAuthUser);
      this.storageService.saveUser(updatedAuthUser);
      console.log('Usuario guardado en localStorage:', updatedAuthUser);
    }
    
    // Recargar el usuario desde el backend para tener la versión más reciente
    // (aunque el backend tenga datos viejos, ya tenemos los nuevos en this.user)
    setTimeout(() => {
      this.loadUser();
    }, 500);
  }

  getRolesDisplay(roles: string[]): string {
    if (!roles || roles.length === 0) return 'Sin roles';
    const uniqueRoles = [...new Set(roles)];
    return uniqueRoles.join(', ');
  }

  goBack(): void {
    this.router.navigate(['/admin/users']);
  }
}
