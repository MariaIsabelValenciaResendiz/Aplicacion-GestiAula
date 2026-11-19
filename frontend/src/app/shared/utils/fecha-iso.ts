/**
 * Utilidad compartida: devuelve una fecha como "aaaa-mm-dd" (el formato de <input type="date">
 * y el que espera la API). Usa la fecha local del navegador, no la UTC, para que
 * a las 7 p. m. en México no marque el día siguiente.
 *
 * @param fecha Fecha a convertir. Por omisión, hoy.
 */
export function fechaIso(fecha: Date = new Date()): string {
  const mes = String(fecha.getMonth() + 1).padStart(2, '0');
  const dia = String(fecha.getDate()).padStart(2, '0');
  return `${fecha.getFullYear()}-${mes}-${dia}`;
}
