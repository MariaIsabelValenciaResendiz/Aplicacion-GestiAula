import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SesionService } from '../services/sesion.service';

export const tokenInterceptor: HttpInterceptorFn = (peticion, siguiente) => {
  const sesion = inject(SesionService);
  const router = inject(Router);

  const esDeLaApi = peticion.url.startsWith(environment.apiUrl);
  const token = sesion.token();

  const peticionFinal =
    esDeLaApi && token
      ? peticion.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : peticion;

  return siguiente(peticionFinal).pipe(
    catchError((error: HttpErrorResponse) => {
      const esLogin = peticion.url.endsWith('/auth/login');

      if (error.status === 401 && esDeLaApi && !esLogin) {
        sesion.cerrar();
        router.navigateByUrl('/login');
      }

      return throwError(() => error);
    })
  );
};