export interface ScoringStrategy {
  nombre: string;
  descripcion: string;
  activa: boolean;
  tipoConfiguracion: string;
  configuracion: ScoringConfiguration;
}

export interface CreateScoringStrategy {
  nombre: string;
  descripcion: string;
  tipoConfiguracion: string;
  configuracion: ScoringConfiguration;
}

export interface UpdateScoringStrategy {
  descripcion?: string;
  configuracion?: ScoringConfiguration;
}

export interface ScoringConfiguration {
  [key: string]: unknown;
}

export interface PuntuacionPorAtraccionConfig extends ScoringConfiguration {
  puntosPorAtraccion: number;
}

export interface PuntuacionComboConfig extends ScoringConfiguration {
  puntosPorCombo: number;
  cantidadAtracciones: number;
}

export interface PuntuacionPorEventoConfig extends ScoringConfiguration {
  puntosPorEvento: number;
  tipoEvento: string;
}

export interface ConfigurationType {
  id: string;
  name: string;
  description: string;
  isPlugin: boolean;
}

export interface ConfigurationSchema {
  isPlugin: boolean;
  typeIdentifier: string;
  name: string;
  description: string;
  schema: {
    type: string;
    properties: Record<string, ConfigurationProperty>;
    required: string[];
  };
}

export interface ConfigurationProperty {
  name: string;
  displayName: string;
  type: string;
  required: boolean;
  description: string;
}
