/**
 * Ciclo para la lista desplegable (GET /api/director/ciclos).
 * Solo se usan los campos que necesita esta pantalla.
 */
export interface CicloOpcion {
  id: number;

  // Años consecutivos, ej. "2026-2027".
  nombre: string;

  // PorIniciar | EnCurso | Finalizado. Sirve para elegir solo el ciclo en curso al abrir.
  estado: string;
}
