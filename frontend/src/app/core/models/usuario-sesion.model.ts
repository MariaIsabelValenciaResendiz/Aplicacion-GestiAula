export type RolUsuario = 'Director' | 'Profesor' | 'Tutor';

export interface UsuarioSesion {
  id: number;
  nombre: string;
  rol: RolUsuario;
  token: string;
}