/** Lo que se envía para crear un ciclo (POST /api/director/ciclos). */
export interface NuevoCiclo {
  // Años consecutivos, ej. "2026-2027". Si ya existe, la API responde 409.
  nombre: string;

  // Formato aaaa-mm-dd.
  fechaInicio: string;
  fechaFin: string;

  descripcion: string;

  // true: el ciclo nuevo arranca con los mismos grupos del ciclo anterior.
  copiarGruposDelCicloAnterior: boolean;
}
