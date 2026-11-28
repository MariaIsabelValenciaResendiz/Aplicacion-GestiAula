import { Routes } from '@angular/router';
import { rolGuard } from './core/guards/rol.guard';
import { Login } from './features/auth/login/login';
import { RegistrarAlumno } from './features/registrar-alumno/registrar-alumno';
import { RegistrarAsignatura } from './features/registrar-asignatura/registrar-asignatura';
import { ProfesorLayout } from './features/profesor/layout/profesor-layout';
import { MenuProfesor } from './features/profesor/menu-profesor/menu-profesor';
import { RegistroTrabajo } from './features/registro-trabajo/registro-trabajo';
import { PaseLista } from './features/pase-lista/pase-lista';
import { Calificaciones } from './features/calificaciones/calificaciones';
import { MenuDirector } from './features/director/menu-director/menu-director';
import { Docentes } from './features/director/docentes/docentes';
import { Ciclos } from './features/director/ciclos/ciclos';
import { InformacionGrupos } from './features/director/informacion-grupos/informacion-grupos';
import { BusquedaAlumnos } from './features/director/busqueda-alumnos/busqueda-alumnos';
import { VistaTutor } from './features/vista-tutor/vista-tutor';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },

  // Marco del Profesor (encabezado con fecha). Solo entra quien inició sesión como Profesor;
  // cada pantalla se dibuja dentro del marco.
  {
    path: 'profesor',
    component: ProfesorLayout,
    canActivate: [rolGuard('Profesor')],
    children: [
      { path: '', component: MenuProfesor },
      { path: 'registrar-alumno', component: RegistrarAlumno },
      { path: 'asignaturas', component: RegistrarAsignatura },
      { path: 'actividades', component: RegistroTrabajo, data: { tipo: 'Actividad' } },
      { path: 'examenes', component: RegistroTrabajo, data: { tipo: 'Examen' } },
      { path: 'calificaciones', component: Calificaciones },
      { path: 'lista-grupal', component: PaseLista },
    ],
  },

  // Menú del Director y sus pantallas (protegidas por rol).
  { path: 'director', component: MenuDirector, canActivate: [rolGuard('Director')] },
  { path: 'director/docentes', component: Docentes, canActivate: [rolGuard('Director')] },
  { path: 'director/ciclos', component: Ciclos, canActivate: [rolGuard('Director')] },
  { path: 'director/informacion-grupos', component: InformacionGrupos, canActivate: [rolGuard('Director')] },
  { path: 'director/busqueda-alumnos', component: BusquedaAlumnos, canActivate: [rolGuard('Director')] },

  // Vista del Tutor (solo lectura). Solo entra quien inició sesión como Tutor.
  { path: 'tutor', component: VistaTutor, canActivate: [rolGuard('Tutor')] },

  // Cualquier otra ruta regresa al login (debe ir al final).
  { path: '**', redirectTo: 'login' },
];
