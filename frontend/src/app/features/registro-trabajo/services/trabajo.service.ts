import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { AlumnoLista } from '../models/alumno-lista.model';
import { AsignaturaOpcion } from '../models/asignatura-opcion.model';
import { GrupoOpcion } from '../models/grupo-opcion.model';
import { NuevoTrabajo } from '../models/nuevo-trabajo.model';

/**
 * Servicio (Model): habla con la API para registrar actividades y exámenes.
 * No tiene lógica de pantalla. La URL base sale de environment.apiUrl.
 */
@Injectable({ providedIn: 'root' })
export class TrabajoService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  /** Grupos del profesor (selector de grupo). */
  grupos(): Observable<GrupoOpcion[]> {
    return this.http.get<GrupoOpcion[]>(`${this.base}/profesor/grupos`, this.opciones());
  }

  /** Materias de un grupo (selector de materia). */
  asignaturas(idGrupo: number): Observable<AsignaturaOpcion[]> {
    return this.http.get<AsignaturaOpcion[]>(`${this.base}/asignaturas`, {
      ...this.opciones(),
      params: { grupoId: idGrupo }
    });
  }

  /** Alumnos de un grupo (filas de la tabla de calificaciones). */
  alumnos(idGrupo: number): Observable<AlumnoLista[]> {
    return this.http.get<AlumnoLista[]>(`${this.base}/alumnos`, {
      ...this.opciones(),
      params: { grupoId: idGrupo }
    });
  }

  /** Guarda el trabajo con la calificación de cada alumno. */
  guardar(datos: NuevoTrabajo): Observable<unknown> {
    return this.http.post(`${this.base}/trabajos`, datos, this.opciones());
  }

  /**
   * PROVISIONAL: mientras no exista el login real, la API identifica al profesor
   * con este encabezado (solo funciona en Development). Se reemplazará por el token.
   */
  private opciones(): { headers: HttpHeaders } {
    return { headers: new HttpHeaders({ 'X-Profesor-Id': '1' }) };
  }
}
