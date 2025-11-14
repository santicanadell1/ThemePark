import { Component, OnDestroy, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { ScoringStrategiesService } from '../../services/scoring-strategies.service';
import { ScoringStrategy, CreateScoringStrategy, ScoringStrategyFormData, UpdateScoringStrategyData, isPluginStrategy, isNativeStrategy } from '../../models/scoring-strategy.model';
import { ScoringStrategyCardComponent } from '../../components/scoring-strategy-card/scoring-strategy-card.component';
import { ScoringStrategyFormComponent } from '../../components/scoring-strategy-form/scoring-strategy-form.component';

@Component({
  selector: 'app-scoring-strategies-admin',
  imports: [CommonModule, ScoringStrategyCardComponent, ScoringStrategyFormComponent],
  templateUrl: './scoring-strategies-admin.component.html',
  styleUrls: ['./scoring-strategies-admin.component.css', './scoring-strategy-detail.css']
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
  strategyToView = signal<ScoringStrategy | null>(null);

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
  }

  closeForm(): void {
    this.showCreateForm.set(false);
    this.showEditForm.set(false);
    this.strategyToEdit.set(null);
  }

  openEditForm(strategy: ScoringStrategy): void {
    this.strategyToEdit.set(strategy);
    this.showEditForm.set(true);
  }

  handleCreateSubmit(formData: CreateScoringStrategy): void {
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

  handleEditSubmit(formData: ScoringStrategyFormData): void {
    const strategy = this.strategyToEdit();
    if (!strategy) {
      return;
    }

    this.isLoading.set(true);
    this.error.set(null);

    const updateData: UpdateScoringStrategyData = {
      descripcion: formData.descripcion,
      configuracion: formData.configuracion,
      tipoConfiguracion: formData.tipoConfiguracion,
      isPlugin: formData.isPlugin,
      algoritmo: isNativeStrategy(strategy) ? strategy.algoritmo : undefined
    };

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

  openDetails(strategy: ScoringStrategy): void {
    this.strategyToView.set(strategy);
  }

  closeDetails(): void {
    this.strategyToView.set(null);
  }

  getDetailedConfiguration(strategy: ScoringStrategy): Array<{label: string, value: string}> {
    const result: Array<{label: string, value: string}> = [];

    if (isPluginStrategy(strategy)) {
      try {
        const config = JSON.parse(strategy.configurationJson);
        const typeId = strategy.tipoConfiguracion || strategy.pluginTypeIdentifier;
        result.push({label: 'Tipo de Plugin', value: this.getTypeDisplayName(strategy) || typeId || 'Plugin'});
        this.formatConfigurationToDetail(config, result);
      } catch {
        result.push({label: 'Configuración', value: 'Error al cargar configuración de plugin'});
      }
      return result;
    }

    const config = strategy.configuracion;
    if (!config || typeof config !== 'object') {
      result.push({label: 'Configuración', value: 'Sin configuración'});
      return result;
    }

    this.formatConfigurationToDetail(config, result);
    return result;
  }

  private formatConfigurationToDetail(config: Record<string, unknown>, result: Array<{label: string, value: string}>): void {
    Object.entries(config).forEach(([key, value]) => {
      const formattedKey = this.formatKey(key);

      if (typeof value === 'object' && value !== null && !Array.isArray(value)) {
        Object.entries(value).forEach(([k, v]) => {
          result.push({label: this.formatKey(k), value: String(v)});
        });
      } else if (Array.isArray(value)) {
        result.push({label: formattedKey, value: value.join(', ')});
      } else {
        if (key.toLowerCase() === 'tipo') {
          if (typeof value === 'number') {
            const tipoMap: Record<number, string> = {
              0: 'Puntuación por Atracción',
              1: 'Puntuación Combo',
              2: 'Puntuación por Evento'
            };
            result.push({label: formattedKey, value: tipoMap[value] || String(value)});
          } else {
            result.push({label: formattedKey, value: String(value)});
          }
        } else {
          result.push({label: formattedKey, value: String(value)});
        }
      }
    });
  }

  private formatKey(key: string): string {
    return key
      .replace(/([A-Z])/g, ' $1')
      .replace(/^./, str => str.toUpperCase())
      .trim();
  }

  getTypeDisplayName(strategy: ScoringStrategy): string {
    const typeMap: Record<string, string> = {
      'PuntuacionPorAtraccion': 'Puntuación por Atracción',
      'PuntuacionCombo': 'Puntuación Combo',
      'PuntuacionPorEvento': 'Puntuación por Evento',
      'PuntuacionPorHora': 'Puntuación por Hora'
    };

    return typeMap[strategy.tipoConfiguracion] || strategy.tipoConfiguracion;
  }
}
