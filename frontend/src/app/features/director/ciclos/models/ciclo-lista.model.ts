import { EstadoCiclo } from './estado-ciclo.model';

/** Ciclo tal como lo devuelve la lista (GET /api/director/ciclos). Una fila de la tabla. */
export interface CicloLista {
  id: number;

  // Años consecutivos, ej. "2026-2027".
  nombre: string;

  estado: EstadoCiclo;

  // Formato aaaa-mm-dd.
  fechaInicio: string;
  fechaFin: string;
}
