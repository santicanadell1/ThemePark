import { Component, OnDestroy, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { ScoringStrategiesService } from '../../services/scoring-strategies.service';
import { ScoringStrategy, CreateScoringStrategy, UpdateScoringStrategy } from '../../models/scoring-strategy.model';
import { ScoringStrategyCardComponent } from '../../components/scoring-strategy-card/scoring-strategy-card.component';
import { ScoringStrategyFormComponent } from '../../components/scoring-strategy-form/scoring-strategy-form.component';

@Component({
  selector: 'app-scoring-strategies-admin',
  imports: [CommonModule, ScoringStrategyCardComponent, ScoringStrategyFormComponent],
  templateUrl: './scoring-strategies-admin.component.html',
  styleUrl: './scoring-strategies-admin.component.css'
})
export class ScoringStrategiesAdminComponent implements OnInit, OnDestroy {
  strategies = signal<ScoringStrategy[]>([]);
  isLoading = signal(false);
  error = signal<string | null>(null);
  successMessage = signal<string | null>(null);

  showCreateForm = signal(false);
  showEditForm = signal(false);
  strategyToEdit = signal<ScoringStrategy | null>(null);
  strategyToDelete = signal<ScoringStrategy | null>(null);
  strategyToActivate = signal<ScoringStrategy | null>(null);

  private subscriptions = new Subscription();

  constructor(
    private scoringStrategiesService: ScoringStrategiesService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadAllStrategies();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadAllStrategies(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.scoringStrategiesService.getAllStrategies().subscribe({
      next: (strategies) => {
        this.strategies.set(strategies);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al cargar estrategias de puntuación');
        this.isLoading.set(false);
      }
    });

    this.subscriptions.add(sub);
  }

  openCreateForm(): void {
    this.showCreateForm.set(true);
    this.showEditForm.set(false);
    this.strategyToEdit.set(null);
  }

  openEditForm(nombre: string): void {
    const strategy = this.strategies().find(s => s.nombre === nombre);
    if (strategy) {
      this.strategyToEdit.set(strategy);
      this.showEditForm.set(true);
      this.showCreateForm.set(false);
    }
  }

  closeForm(): void {
    this.showCreateForm.set(false);
    this.showEditForm.set(false);
    this.strategyToEdit.set(null);
  }

  handleCreateSubmit(formData: CreateScoringStrategy): void {
    console.log('handleCreateSubmit received:', formData);
    console.log('formData.configuracion:', formData.configuracion);
    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.scoringStrategiesService.createStrategy(formData).subscribe({
      next: () => {
        this.successMessage.set('Estrategia creada exitosamente');
        this.closeForm();
        this.loadAllStrategies();
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al crear la estrategia');
        this.isLoading.set(false);
        this.closeForm();
      }
    });

    this.subscriptions.add(sub);
  }

  handleEditSubmit(formData: UpdateScoringStrategy): void {
    const strategy = this.strategyToEdit();
    if (!strategy) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const updateData: UpdateScoringStrategy = {};

    if (formData.descripcion !== undefined && formData.descripcion !== strategy.descripcion) {
      updateData.descripcion = formData.descripcion;
    }

    if (formData.configuracion !== undefined) {
      const configChanged = JSON.stringify(formData.configuracion) !== JSON.stringify(strategy.configuracion);
      if (configChanged) {
        updateData.configuracion = formData.configuracion;
      }
    }

    const sub = this.scoringStrategiesService.updateStrategy(strategy.nombre, updateData).subscribe({
      next: () => {
        this.successMessage.set('Estrategia actualizada exitosamente');
        this.closeForm();
        this.loadAllStrategies();
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al actualizar la estrategia');
        this.isLoading.set(false);
        this.closeForm();
      }
    });

    this.subscriptions.add(sub);
  }

  confirmActivate(nombre: string): void {
    const strategy = this.strategies().find(s => s.nombre === nombre);
    if (strategy) {
      this.strategyToActivate.set(strategy);
    }
  }

  cancelActivate(): void {
    this.strategyToActivate.set(null);
  }

  executeActivate(): void {
    const strategy = this.strategyToActivate();
    if (!strategy) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.scoringStrategiesService.activateStrategy(strategy.nombre).subscribe({
      next: () => {
        this.successMessage.set('Estrategia activada exitosamente');
        this.strategyToActivate.set(null);
        this.loadAllStrategies();
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al activar la estrategia');
        this.isLoading.set(false);
        this.strategyToActivate.set(null);
      }
    });

    this.subscriptions.add(sub);
  }

  confirmDelete(nombre: string): void {
    const strategy = this.strategies().find(s => s.nombre === nombre);
    if (strategy) {
      this.strategyToDelete.set(strategy);
    }
  }

  cancelDelete(): void {
    this.strategyToDelete.set(null);
  }

  executeDelete(): void {
    const strategy = this.strategyToDelete();
    if (!strategy) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.scoringStrategiesService.deleteStrategy(strategy.nombre).subscribe({
      next: () => {
        this.successMessage.set('Estrategia eliminada exitosamente');
        this.strategyToDelete.set(null);
        this.loadAllStrategies();
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al eliminar la estrategia');
        this.isLoading.set(false);
        this.strategyToDelete.set(null);
      }
    });

    this.subscriptions.add(sub);
  }

  deactivateAllStrategies(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const sub = this.scoringStrategiesService.deactivateStrategies().subscribe({
      next: () => {
        this.successMessage.set('Todas las estrategias han sido desactivadas');
        this.loadAllStrategies();
        setTimeout(() => this.successMessage.set(null), 3000);
      },
      error: (err) => {
        this.error.set(err.error?.message || 'Error al desactivar las estrategias');
        this.isLoading.set(false);
      }
    });

    this.subscriptions.add(sub);
  }

  backToHome(): void {
    this.router.navigate(['/']);
  }
}
