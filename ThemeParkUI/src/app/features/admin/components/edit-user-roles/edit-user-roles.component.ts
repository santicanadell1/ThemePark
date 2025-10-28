import { Component, Input, Output, EventEmitter, OnInit, signal, OnDestroy, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../services/admin.service';
import { UserList } from '../../models/user-list.model';
import { UpdateUserRoles, RoleStringToEnum, MembershipStringToEnum, RolEnum } from '../../models/update-user-roles.model';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-edit-user-roles',
  imports: [CommonModule, FormsModule],
  templateUrl: './edit-user-roles.component.html',
  styleUrl: './edit-user-roles.component.css'
})
export class EditUserRolesComponent implements OnInit, OnDestroy, OnChanges {
  @Input() user!: UserList;
  @Output() onCancel = new EventEmitter<void>();
  @Output() onRolesUpdated = new EventEmitter<UserList>();

  availableRoles = ['OperadorAtraccion', 'Visitante', 'AdministradorParque'];
  availableMemberships = ['Estándar', 'Premium', 'VIP'];
  selectedRoles = signal<Set<string>>(new Set());
  selectedMembership = signal<string>('Estándar');
  isLoading = signal(false);
  error = signal<string | null>(null);

  private subscriptions = new Subscription();

  constructor(private adminService: AdminService) {}

  ngOnInit(): void {
    this.initializeFromUser();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['user'] && !changes['user'].firstChange) {
      this.initializeFromUser();
    }
  }

  private initializeFromUser(): void {
    // Inicializar con los roles actuales del usuario
    if (this.user && this.user.roles) {
      const uniqueRoles = new Set(this.user.roles);
      this.selectedRoles.set(uniqueRoles);
      console.log('Roles inicializados:', this.user.roles);
    }
    
    // Inicializar con el nivel de membresía actual
    if (this.user && this.user.nivelMembresia) {
      this.selectedMembership.set(this.user.nivelMembresia);
      console.log('Nivel de membresía inicializado:', this.user.nivelMembresia);
    }
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  toggleRole(role: string): void {
    const current = new Set(this.selectedRoles());
    if (current.has(role)) {
      current.delete(role);
    } else {
      current.add(role);
    }
    this.selectedRoles.set(current);
  }

  isRoleSelected(role: string): boolean {
    return this.selectedRoles().has(role);
  }

  get showMembershipSelector(): boolean {
    return this.selectedRoles().has('Visitante');
  }

  cancel(): void {
    this.onCancel.emit();
  }

  save(): void {
    if (this.selectedRoles().size === 0) {
      this.error.set('Debe seleccionar al menos un rol');
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const rolesArray = Array.from(this.selectedRoles());
    
    // Convertir strings a números usando el mapeo
    const rolesNumeros = rolesArray.map(roleStr => {
      const roleNum = RoleStringToEnum[roleStr];
      if (roleNum === undefined) {
        console.error(`Rol desconocido: ${roleStr}`);
        return RolEnum.Visitante; // valor por defecto
      }
      return roleNum;
    });

    // Convertir nivel de membresía a número
    const nivelMembresiaNumero = MembershipStringToEnum[this.selectedMembership()];

    const updateData: UpdateUserRoles = { 
      roles: rolesNumeros,
      nivelMembresia: nivelMembresiaNumero !== undefined ? nivelMembresiaNumero : 0
    };

    console.log('Enviando datos:', updateData);

    const sub = this.adminService.updateUserRoles(this.user.id, updateData).subscribe({
      next: (updatedUser) => {
        this.isLoading.set(false);
        this.onRolesUpdated.emit(updatedUser);
      },
      error: (err) => {
        console.error('Error al actualizar:', err);
        this.error.set(err.error?.message || 'Error al actualizar roles');
        this.isLoading.set(false);
      }
    });

    this.subscriptions.add(sub);
  }
}
