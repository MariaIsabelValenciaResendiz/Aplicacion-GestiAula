import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { RolUsuario } from '../models/usuario-sesion.model';
import { SesionService } from '../services/sesion.service';

export const rolGuard = (rol: RolUsuario): CanActivateFn => () => {
  const sesion = inject(SesionService);
  const router = inject(Router);

  return sesion.usuario()?.rol === rol ? true : router.createUrlTree(['/login']);
};