export type RolUsuario = 'Director' | 'Profesor' | 'Tutor';

export interface LoginResponse {
  id: number;
  nombre: string;
  rol: RolUsuario;
}