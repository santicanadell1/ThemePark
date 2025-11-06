import { Component, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ScoringStrategy } from '../../models/scoring-strategy.model';

@Component({
  selector: 'app-scoring-strategy-card',
  imports: [CommonModule],
  templateUrl: './scoring-strategy-card.component.html',
  styleUrl: './scoring-strategy-card.component.css'
})
export class ScoringStrategyCardComponent {
  strategy = input.required<ScoringStrategy>();
  showActions = input<boolean>(false);

  onEdit = output<string>();
  onDelete = output<string>();
  onActivate = output<string>();

  editStrategy(): void {
    this.onEdit.emit(this.strategy().nombre);
  }

  deleteStrategy(): void {
    this.onDelete.emit(this.strategy().nombre);
  }

  activateStrategy(): void {
    this.onActivate.emit(this.strategy().nombre);
  }

  getConfigurationSummary(): string {
    const strategy = this.strategy();

    // Para plugins, usar configurationJson si existe
    if ((strategy as any).esPlugin && (strategy as any).configurationJson) {
      try {
        const config = JSON.parse((strategy as any).configurationJson);
        const entries = Object.entries(config);

        if (entries.length === 0) {
          return 'Sin configuración';
        }

        return entries
          .map(([key, value]) => {
            if (typeof value === 'object' && value !== null) {
              return `${this.formatKey(key)}: ${JSON.stringify(value)}`;
            }
            return `${this.formatKey(key)}: ${value}`;
          })
          .join(' | ');
      } catch {
        return 'Configuración de plugin';
      }
    }

    // Para tipos nativos, usar configuracion
    const config = strategy.configuracion;

    if (!config || typeof config !== 'object') {
      return 'Sin configuración';
    }

    const entries = Object.entries(config);

    if (entries.length === 0) {
      return 'Sin configuración';
    }

    return entries
      .filter(([key]) => key.toLowerCase() !== 'tipo') // Filtrar el campo "tipo"
      .map(([key, value]) => {
        if (typeof value === 'object' && value !== null) {
          // Para objetos, mostrar de forma más legible
          const objEntries = Object.entries(value);
          const objStr = objEntries.map(([k, v]) => `${k}: ${v}`).join(', ');
          return `${this.formatKey(key)}: ${objStr}`;
        }
        return `${this.formatKey(key)}: ${value}`;
      })
      .join(' | ');
  }

  private formatKey(key: string): string {
    return key
      .replace(/([A-Z])/g, ' $1')
      .replace(/^./, str => str.toUpperCase())
      .trim();
  }

  getTypeDisplayName(): string {
    const typeMap: Record<string, string> = {
      'PuntuacionPorAtraccion': 'Puntuación por Atracción',
      'PuntuacionCombo': 'Puntuación Combo',
      'PuntuacionPorEvento': 'Puntuación por Evento',
      'PuntuacionPorHora': 'Puntuación por Hora'
    };

    return typeMap[this.strategy().tipoConfiguracion] || this.strategy().tipoConfiguracion;
  }
}
