import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../../environments/environment';
import { AlumnoDetalle } from '../models/alumno-detalle.model';
import { AlumnoResumen } from '../models/alumno-resumen.model';

/**
 * Servicio (Model): habla con la API para la pantalla Búsqueda de alumnos del Director.
 * La URL base sale de environment.apiUrl y el token de la sesión lo agrega el interceptor.
 */
@Injectable({ providedIn: 'root' })
export class BusquedaAlumnosService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/director/alumnos`;

  /** Alumnos que coinciden con el texto (nombre, apellidos o expediente). Vacío = los primeros. */
  buscar(texto: string): Observable<AlumnoResumen[]> {
    return this.http.get<AlumnoResumen[]>(this.base, { params: { busqueda: texto } });
  }

  /** Datos, actividades, exámenes y asistencias por mes de un alumno. */
  detalle(alumnoId: number): Observable<AlumnoDetalle> {
    return this.http.get<AlumnoDetalle>(`${this.base}/${alumnoId}`);
  }
}
