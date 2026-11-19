import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { RegistrarAlumno } from './features/registrar-alumno/registrar-alumno';
import { VistaTutor } from './features/vista-tutor/vista-tutor';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },

  // Pantalla Registrar alumno + tutor. La ruta debe coincidir con la opción del menú del Profesor.
  { path: 'profesor/registrar-alumno', component: RegistrarAlumno },

  // Pantalla de consulta del Tutor (solo lectura).
  { path: 'tutor', component: VistaTutor },
];
