import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { RegistrarAlumno } from './features/registrar-alumno/registrar-alumno';
import { ProfesorLayout } from './features/profesor/layout/profesor-layout';
import { MenuProfesor } from './features/profesor/menu-profesor/menu-profesor';
import { EnConstruccion } from './features/profesor/en-construccion/en-construccion';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },

  // Marco del Profesor (encabezado con fecha). Cada pantalla se dibuja dentro de él.
  {
    path: 'profesor',
    component: ProfesorLayout,
    children: [
      { path: '', component: MenuProfesor },
      { path: 'registrar-alumno', component: RegistrarAlumno },
      // Pantallas provisionales: cada bloque posterior reemplaza la suya.
      { path: 'asignaturas', component: EnConstruccion },
      { path: 'actividades', component: EnConstruccion },
      { path: 'examenes', component: EnConstruccion },
      { path: 'calificaciones', component: EnConstruccion },
      { path: 'lista-grupal', component: EnConstruccion },
    ],
  },
];