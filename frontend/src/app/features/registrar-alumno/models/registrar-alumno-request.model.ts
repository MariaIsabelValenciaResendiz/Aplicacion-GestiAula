import { DatosTutor } from './datos-tutor.model';

/**
 * Lo que se envía a la API para registrar un alumno junto con su tutor.
 * No lleva el profesor: la API lo identifica por la sesión.
 */
export interface RegistrarAlumnoRequest {
  idGrupo: number;
  nombre: string;
  apellido1: string;
  apellido2: string;
  curp: string;

  // Formato aaaa-mm-dd, que es el que entrega el campo de fecha.
  fechaNacimiento: string;

  direccion: string;
  tutor: DatosTutor;
}