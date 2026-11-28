import { CicloLista } from './ciclo-lista.model';

/** Detalle de un ciclo (GET /api/director/ciclos/{id}): lo de la lista más la descripción. */
export interface Ciclo extends CicloLista {
  descripcion: string | null;
}
