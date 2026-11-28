/**
 * Lo que responde la API al registrar un docente (201).
 * El expediente lo genera el sistema y es el usuario con el que entra el docente.
 */
export interface RegistrarDocenteResponse {
  id: number;
  expediente: string;
}
