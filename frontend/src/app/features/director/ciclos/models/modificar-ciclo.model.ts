/** Lo que se envía para modificar un ciclo (PUT /api/director/ciclos/{id}). El nombre no cambia. */
export interface ModificarCiclo {
  // Formato aaaa-mm-dd.
  fechaInicio: string;
  fechaFin: string;

  descripcion: string;
}
