import { Routes } from '@angular/router';

import { RegistrarAlumno } from './features/registrar-alumno/registrar-alumno';

export const routes: Routes = [
  // Pantalla Registrar alumno + tutor. La ruta debe coincidir con la opción del menú del Profesor.
  { path: 'profesor/registrar-alumno', component: RegistrarAlumno },
];