import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';
import { NuevaAsistencia } from '../models/nueva-asistencia.model';

/**
 * Servicio (Model): envía el pase de lista a la API.
 * Los grupos y alumnos se piden con ConsultasGrupoService (compartido).
 */
@Injectable({ providedIn: 'root' })
export class AsistenciaService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  /** Guarda la asistencia de todo el grupo en la fecha indicada. */
  guardar(datos: NuevaAsistencia): Observable<unknown> {
    return this.http.post(`${this.base}/asistencias`, datos, {
      // PROVISIONAL: identifica al profesor hasta que exista el login real.
      headers: new HttpHeaders({ 'X-Profesor-Id': '1' })
    });
  }
}
