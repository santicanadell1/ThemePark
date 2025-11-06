import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  ScoringStrategy,
  CreateScoringStrategy,
  UpdateScoringStrategy,
  ConfigurationType,
  ConfigurationSchema
} from '../models/scoring-strategy.model';

@Injectable({
  providedIn: 'root'
})
export class ScoringStrategiesService {
  private apiUrl = `${environment.apiUrl}/scoring/strategies`;

  isLoading = signal(false);
  error = signal<string | null>(null);

  // Mapa de tipos nativos a enums del backend
  private readonly nativeTypeMap: Record<string, number> = {
    'PuntuacionPorAtraccion': 0,
    'PuntuacionCombo': 1,
    'PuntuacionPorEvento': 2
  };

  constructor(private http: HttpClient) {}

  getAllStrategies(): Observable<ScoringStrategy[]> {
    return this.http.get<ScoringStrategy[]>(this.apiUrl);
  }

  getStrategyByName(nombre: string): Observable<ScoringStrategy> {
    return this.http.get<ScoringStrategy>(`${this.apiUrl}/${nombre}`);
  }

  createStrategy(strategy: CreateScoringStrategy & { isPlugin?: boolean }): Observable<ScoringStrategy> {
    console.log('createStrategy service called with:', strategy);
    console.log('strategy.configuracion:', strategy.configuracion);

    // Transformar al formato del backend DTO
    const backendDto: Record<string, unknown> = {
      Nombre: strategy.nombre,
      Descripcion: strategy.descripcion
    };

    // Determinar si es plugin o tipo nativo
    const isPlugin = strategy.isPlugin ?? false;

    if (isPlugin) {
      // Para plugins: PluginTypeIdentifier + ConfigurationJson (JSON string con PascalCase)
      backendDto['PluginTypeIdentifier'] = strategy.tipoConfiguracion;
      const configPascalCase = this.transformPluginConfigToPascalCase(strategy.configuracion);
      backendDto['ConfigurationJson'] = JSON.stringify(configPascalCase);
    } else {
      // Para tipos nativos: Algoritmo (enum) + Configuracion (object con PascalCase)
      const algoritmoEnum = this.nativeTypeMap[strategy.tipoConfiguracion];
      if (algoritmoEnum !== undefined) {
        backendDto['Algoritmo'] = algoritmoEnum;
        backendDto['Configuracion'] = this.transformConfigurationToPascalCase(
          strategy.tipoConfiguracion,
          strategy.configuracion
        );
      }
    }

    console.log('Transformed backend DTO:', backendDto);
    console.log('JSON.stringify(backendDto):', JSON.stringify(backendDto));

    return this.http.post<ScoringStrategy>(this.apiUrl, backendDto);
  }

  private transformPluginConfigToPascalCase(config: Record<string, unknown>): Record<string, unknown> {
    // Transformar hourMultipliers a HourMultipliers (PascalCase para plugins)
    const transformed: Record<string, unknown> = {};

    Object.keys(config).forEach(key => {
      // Capitalizar la primera letra para PascalCase
      const pascalKey = key.charAt(0).toUpperCase() + key.slice(1);
      transformed[pascalKey] = config[key];
    });

    return transformed;
  }

  private transformConfigurationToPascalCase(typeId: string, config: Record<string, unknown>): Record<string, unknown> {
    if (typeId === 'PuntuacionPorAtraccion') {
      // Transformar: { montanaRusa, simulador, espectaculo, zonaInteractiva }
      // A: { tipo: "PuntuacionPorAtraccion", Valores: { "MontañaRusa": x, "Simulador": y, "Espectaculo": z, "ZonaInteractiva": w } }
      return {
        tipo: 'PuntuacionPorAtraccion',
        Valores: {
          'MontañaRusa': Number(config['montanaRusa'] || 0),
          'Simulador': Number(config['simulador'] || 0),
          'Espectaculo': Number(config['espectaculo'] || 0),
          'ZonaInteractiva': Number(config['zonaInteractiva'] || 0)
        }
      };
    } else if (typeId === 'PuntuacionCombo') {
      // Transformar: { ventanaTemporalMinutos, bonusMultiplicador, minimoAtracciones }
      // A: { tipo: "PuntuacionCombo", VentanaTemporalMinutos, BonusMultiplicador, MinimoAtracciones }
      return {
        tipo: 'PuntuacionCombo',
        VentanaTemporalMinutos: Number(config['ventanaTemporalMinutos'] || 0),
        BonusMultiplicador: Number(config['bonusMultiplicador'] || 0),
        MinimoAtracciones: Number(config['minimoAtracciones'] || 0)
      };
    } else if (typeId === 'PuntuacionPorEvento') {
      // Transformar: { evento, puntos }
      // A: { tipo: "PuntuacionPorEvento", Evento, Puntos }
      return {
        tipo: 'PuntuacionPorEvento',
        Evento: String(config['evento'] || ''),
        Puntos: Number(config['puntos'] || 0)
      };
    }

    return config;
  }

  updateStrategy(nombre: string, strategy: UpdateScoringStrategy & { tipoConfiguracion?: string; isPlugin?: boolean; algoritmo?: number }): Observable<ScoringStrategy> {
    console.log('updateStrategy service called with:', strategy);

    // Transformar al formato del backend DTO
    const backendDto: Record<string, unknown> = {};

    const isPlugin = strategy.isPlugin ?? false;
    const typeId = strategy.tipoConfiguracion || '';

    // Enviar descripción (siempre requerida)
    backendDto['Descripcion'] = strategy.descripcion;

    // Para tipos nativos, enviar el algoritmo
    if (!isPlugin && strategy.algoritmo !== undefined) {
      backendDto['Algoritmo'] = strategy.algoritmo;
    }

    // Enviar configuración si está presente
    if (strategy.configuracion !== undefined) {
      console.log('Configuration received (camelCase):', strategy.configuracion);
      console.log('isPlugin:', isPlugin);
      console.log('typeId:', typeId);

      if (!isPlugin) {
        // Para tipos nativos: transformar a PascalCase con estructura correcta
        const transformedConfig = this.transformConfigurationToPascalCase(
          typeId,
          strategy.configuracion
        );
        console.log('Configuration transformed (PascalCase):', transformedConfig);
        backendDto['Configuracion'] = transformedConfig;
      } else {
        // Para plugins: intentar enviar como objeto con PascalCase
        const configPascalCase = this.transformPluginConfigToPascalCase(strategy.configuracion);
        console.log('Plugin configuration transformed (PascalCase):', configPascalCase);
        backendDto['Configuracion'] = configPascalCase;
      }
    }

    console.log('Transformed backend DTO for update:', backendDto);
    console.log('JSON.stringify(backendDto):', JSON.stringify(backendDto));

    return this.http.patch<ScoringStrategy>(`${this.apiUrl}/${nombre}`, backendDto);
  }

  deleteStrategy(nombre: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${nombre}`);
  }

  activateStrategy(nombre: string): Observable<ScoringStrategy> {
    return this.http.patch<ScoringStrategy>(`${this.apiUrl}/${nombre}/activate`, {});
  }

  deactivateStrategies(): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/deactivate`, {});
  }

  getAvailableTypes(): Observable<ConfigurationType[]> {
    return this.http.get<ConfigurationType[]>(`${this.apiUrl}/available-types`);
  }

  getConfigurationSchema(typeId: string): Observable<ConfigurationSchema> {
    return this.http.get<ConfigurationSchema>(`${this.apiUrl}/config-schema/${typeId}`);
  }
}
