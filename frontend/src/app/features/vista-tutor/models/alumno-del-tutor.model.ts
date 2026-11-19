/**
 * Datos que devuelve la API en GET /tutor/alumno para la barra superior de la
 * pantalla del tutor: su hijo, el grupo y el profesor. Nunca incluye contraseñas.
 */
export interface AlumnoDelTutor {
  nombre: string;
  apellido1: string;
  apellido2: string;

  // Posición del alumno en la lista del grupo (orden alfabético).
  numeroLista: number;

  // Grado y grupo por separado (por ejemplo "5" y "A"); la pantalla los muestra como "5° A".
  grado: string;
  grupo: string;

  // Nombre completo del profesor del grupo. Es null si el grupo aún no tiene profesor.
  profesor: string | null;
  tutor: string;
}
