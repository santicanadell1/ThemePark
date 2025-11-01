export interface Maintenance {
  id: string;
  atraccion: string;
  fecha: string; // formato: yyyy-MM-dd
  horaInicio: string; // formato: HH:mm
  duracionMinutos: number;
  descripcion: string;
  estado: string;
  incidentId?: string;
}

export interface CreateMaintenance {
  fecha: string; // formato: yyyy-MM-dd
  horaInicio: string; // formato: HH:mm
  duracionMinutos: number;
  descripcion: string;
}
