/**
 * Utilidad compartida: convierte una fecha al formato que pide el diseño,
 * por ejemplo "17-noviembre-2026" (día-mes en letra minúscula-año).
 *
 * Se escribe a mano con un arreglo de meses (y no con Intl) para que el
 * resultado sea idéntico en cualquier navegador e idioma del equipo.
 */
const MESES = [
  'enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio',
  'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre'
];

/**
 * @param fecha Fecha a formatear. Por omisión usa el reloj del navegador (hoy).
 * @returns Texto con el formato "d-mes-aaaa".
 */
export function formatearFecha(fecha: Date = new Date()): string {
  return `${fecha.getDate()}-${MESES[fecha.getMonth()]}-${fecha.getFullYear()}`;
}
