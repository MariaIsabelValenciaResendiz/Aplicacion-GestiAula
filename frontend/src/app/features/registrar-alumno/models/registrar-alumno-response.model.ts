/**
 * Lo que responde la API al registrar. Se muestra UNA sola vez al profesor,
 * para que se lo entregue al tutor.
 */
export interface RegistrarAlumnoResponse {
  idAlumno: number;
  expediente: string;
  nombreCompleto: string;
  numeroLista: number;

  // El usuario del tutor es el expediente de su hijo.
  usuarioTutor: string;

  passwordTemporal: string;
}