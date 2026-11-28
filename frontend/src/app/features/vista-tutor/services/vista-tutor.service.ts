import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { AlumnoDelTutor } from '../models/alumno-del-tutor.model';

@Injectable({ providedIn: 'root' })
export class VistaTutorService {
  private readonly http = inject(HttpClient);

  // No se envía ningún id: el servidor toma el alumno del usuario autenticado (token).
  consultarAlumno(): Observable<AlumnoDelTutor> {
    return this.http.get<AlumnoDelTutor>(`${environment.apiUrl}/tutor/alumno`);
  }
}
