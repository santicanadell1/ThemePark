import { Component, OnInit, signal, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { MaintenanceService } from '../../services/maintenance.service';
import { Maintenance, CreateMaintenance } from '../../models/maintenance.model';
import { MaintenanceFormComponent } from '../../components/maintenance-form/maintenance-form.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-maintenance-management',
  imports: [CommonModule, MaintenanceFormComponent],
  templateUrl: './maintenance-management.component.html',
  styleUrl: './maintenance-management.component.css'
})
export class MaintenanceManagementComponent implements OnInit, OnDestroy {
  attractionName = signal<string>('');
  maintenances = signal<Maintenance[]>([]);
  isLoading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  showCancelModal = signal(false);
  maintenanceToCancel = signal<string | null>(null);

  private subscriptions = new Subscription();

  constructor(
    private maintenanceService: MaintenanceService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const nombre = this.route.snapshot.paramMap.get('nombre');
    if (!nombre) {
      this.router.navigate(['/attractions/operator']);
      return;
    }

    this.attractionName.set(nombre);
    this.loadMaintenances();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadMaintenances(): void {
    const nombre = this.attractionName();
    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.maintenanceService.getMaintenancesByAttraction(nombre).subscribe({
      next: (maintenances) => {
        this.maintenances.set(maintenances);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar mantenimientos');
        this.isLoading.set(false);
      }
    });

    this.subscriptions.add(sub);
  }

  handleMaintenanceSubmit(data: CreateMaintenance): void {
    const nombre = this.attractionName();
    this.error.set(null);
    this.successMessage.set(null);

    const sub = this.maintenanceService.createMaintenance(nombre, data).subscribe({
      next: () => {
        this.successMessage.set('Mantenimiento programado exitosamente');
        this.loadMaintenances(); // Recargar mantenimientos desde el backend
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al programar mantenimiento');
      }
    });

    this.subscriptions.add(sub);
  }

  cancelMaintenance(maintenanceId: string): void {
    this.maintenanceToCancel.set(maintenanceId);
    this.showCancelModal.set(true);
  }

  closeCancelModal(): void {
    this.showCancelModal.set(false);
    this.maintenanceToCancel.set(null);
  }

  confirmCancelMaintenance(): void {
    const maintenanceId = this.maintenanceToCancel();
    if (!maintenanceId) return;

    const nombre = this.attractionName();
    this.error.set(null);
    this.successMessage.set(null);
    this.closeCancelModal();

    const sub = this.maintenanceService.deleteMaintenance(nombre, maintenanceId).subscribe({
      next: () => {
        this.successMessage.set('Mantenimiento cancelado exitosamente');
        this.loadMaintenances(); // Recargar mantenimientos desde el backend
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cancelar mantenimiento');
      }
    });

    this.subscriptions.add(sub);
  }

  goBack(): void {
    this.router.navigate(['/attractions/operator']);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString + 'T00:00:00');
    return date.toLocaleDateString('es-ES', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  formatDuration(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;

    if (hours > 0 && mins > 0) {
      return `${hours}h ${mins}min`;
    } else if (hours > 0) {
      return `${hours}h`;
    } else {
      return `${mins}min`;
    }
  }
}
