import { RolUsuario } from '../../../core/models/usuario-sesion.model';

export interface LoginResponse {
  id: number;
  nombre: string;
  rol: RolUsuario;
  token: string;
}