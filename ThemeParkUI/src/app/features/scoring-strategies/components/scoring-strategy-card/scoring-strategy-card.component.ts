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

  onDelete = output<string>();
  onActivate = output<string>();
  onViewDetails = output<ScoringStrategy>();
  onEdit = output<ScoringStrategy>();

  deleteStrategy(): void {
    this.onDelete.emit(this.strategy().nombre);
  }

  activateStrategy(): void {
    this.onActivate.emit(this.strategy().nombre);
  }

  viewDetails(): void {
    this.onViewDetails.emit(this.strategy());
  }

  editStrategy(): void {
    this.onEdit.emit(this.strategy());
  }

  getConfigurationSummary(): string[] {
    const strategy = this.strategy();

    // Para plugins, usar configurationJson si existe
    if ((strategy as any).esPlugin && (strategy as any).configurationJson) {
      try {
        const config = JSON.parse((strategy as any).configurationJson);
        // Agregar el tipo del plugin basado en tipoConfiguracion o pluginTypeIdentifier
        const typeId = strategy.tipoConfiguracion || (strategy as any).pluginTypeIdentifier;
        const typeName = this.getTypeDisplayName() || typeId || 'Plugin';
        const result = [`Tipo: ${typeName}`];
        result.push(...this.formatConfiguration(config));
        return result;
      } catch {
        return ['Configuración de plugin'];
      }
    }

    // Para tipos nativos, usar configuracion
    const config = strategy.configuracion;

    if (!config || typeof config !== 'object') {
      return ['Sin configuración'];
    }

    return this.formatConfiguration(config);
  }

  private formatConfiguration(config: Record<string, any>): string[] {
    const entries = Object.entries(config);

    if (entries.length === 0) {
      return ['Sin configuración'];
    }

    const result: string[] = [];

    entries.forEach(([key, value]) => {
      const formattedKey = this.formatKey(key);

      if (typeof value === 'object' && value !== null) {
        // Para objetos como HourMultipliers o Valores, expandir cada propiedad
        const objEntries = Object.entries(value);

        objEntries.forEach(([k, v]) => {
          result.push(`${this.formatKey(k)}: ${v}`);
        });
      } else {
        // Si es el campo tipo, convertir a nombre legible
        if (key.toLowerCase() === 'tipo') {
          if (typeof value === 'number') {
            const tipoMap: Record<number, string> = {
              0: 'Puntuación por Atracción',
              1: 'Puntuación Combo',
              2: 'Puntuación por Evento'
            };
            result.push(`${formattedKey}: ${tipoMap[value] || value}`);
          } else {
            result.push(`${formattedKey}: ${value}`);
          }
        } else {
          result.push(`${formattedKey}: ${value}`);
        }
      }
    });

    return result;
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
