import { RolUsuario } from '../models/usuario-sesion.model';

export function rutaInicioPorRol(rol: RolUsuario): string {
  switch (rol) {
    case 'Director':
      return '/director';
    case 'Profesor':
      return '/profesor';
    case 'Tutor':
      return '/tutor';
  }
}