import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { AsignaturaOpcion } from '../../../shared/models/asignatura-opcion.model';
import { ReporteCalificaciones } from '../models/reporte-calificaciones.model';

/**
 * Servicio (Model): habla con la API para consultar el reporte de calificaciones.
 * Los grupos los pide ConsultasGrupoService (compartido). La URL base sale de environment.apiUrl.
 */
@Injectable({ providedIn: 'root' })
export class CalificacionesService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  /** Materias de un grupo (selector de materia). */
  asignaturas(idGrupo: number): Observable<AsignaturaOpcion[]> {
    return this.http.get<AsignaturaOpcion[]>(`${this.base}/asignaturas`, {
      ...this.opciones(),
      params: { grupoId: idGrupo }
    });
  }

  /** Reporte de la materia; con bimestre (1 a 5) filtra el periodo, sin él usa todo el ciclo. */
  reporte(idAsignatura: number, bimestre: number | null): Observable<ReporteCalificaciones> {
    let params = new HttpParams().set('idAsignatura', idAsignatura);
    if (bimestre) params = params.set('bimestre', bimestre);
    return this.http.get<ReporteCalificaciones>(`${this.base}/calificaciones`, {
      ...this.opciones(),
      params
    });
  }

  /**
   * PROVISIONAL: mientras no exista el login real, la API identifica al profesor
   * con este encabezado (solo funciona en Development). Se reemplazará por el token.
   */
  private opciones(): { headers: HttpHeaders } {
    return { headers: new HttpHeaders({ 'X-Profesor-Id': '1' }) };
  }
}
