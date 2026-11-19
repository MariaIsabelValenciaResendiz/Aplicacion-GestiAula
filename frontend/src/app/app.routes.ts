import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { RegistrarAlumno } from './features/registrar-alumno/registrar-alumno';
import { RegistrarAsignatura } from './features/registrar-asignatura/registrar-asignatura';
import { ProfesorLayout } from './features/profesor/layout/profesor-layout';
import { MenuProfesor } from './features/profesor/menu-profesor/menu-profesor';
import { EnConstruccion } from './features/profesor/en-construccion/en-construccion';
import { RegistroTrabajo } from './features/registro-trabajo/registro-trabajo';
import { PaseLista } from './features/pase-lista/pase-lista';
import { Calificaciones } from './features/calificaciones/calificaciones';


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
      { path: 'asignaturas', component: RegistrarAsignatura },
      // Pantallas provisionales: cada bloque posterior reemplaza la suya.
      { path: 'actividades', component: RegistroTrabajo, data: { tipo: 'Actividad' } },
      { path: 'examenes', component: RegistroTrabajo, data: { tipo: 'Examen' } },
      { path: 'calificaciones', component: Calificaciones },
     { path: 'lista-grupal', component: PaseLista },
    ],
  },
];